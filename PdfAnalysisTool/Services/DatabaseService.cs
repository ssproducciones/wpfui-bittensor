using PdfAnalysisTool.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace PdfAnalysisTool.Services;

/// <summary>
/// Service for connecting to and querying Microsoft Access databases
/// </summary>
public class DatabaseService : IDisposable
{
    private OleDbConnection? _connection;
    private readonly string _connectionString = string.Empty;

    /// <summary>
    /// Connects to the Access database
    /// </summary>
    public void Connect(string databasePath)
    {
        if (!File.Exists(databasePath))
            throw new FileNotFoundException("Database file not found.", databasePath);

        string provider = databasePath.EndsWith(".accdb", StringComparison.OrdinalIgnoreCase)
            ? "Microsoft.ACE.OLEDB.12.0"
            : "Microsoft.Jet.OLEDB.4.0";

        _connectionString = $"Provider={provider};Data Source={databasePath};Persist Security Info=False;";
        _connection = new OleDbConnection(_connectionString);
        _connection.Open();
    }

    /// <summary>
    /// Disconnects from the database
    /// </summary>
    public void Disconnect()
    {
        _connection?.Close();
        _connection?.Dispose();
        _connection = null;
    }

    /// <summary>
    /// Finds the closest matching job record based on PDF content
    /// </summary>
    public SearchResult FindClosestMatch(PdfAnalysisResult pdfResult)
    {
        if (_connection == null || _connection.State != ConnectionState.Open)
            throw new InvalidOperationException("Database not connected.");

        var records = GetAllRecords();
        
        if (records.Count == 0)
        {
            return new SearchResult
            {
                IsMatchFound = false,
                SearchQuery = pdfResult.ExtractedText.Substring(0, Math.Min(100, pdfResult.ExtractedText.Length))
            };
        }

        // Calculate similarity scores for each record
        var scoredRecords = records.Select(r => new
        {
            Record = r,
            Score = CalculateSimilarityScore(pdfResult, r)
        })
        .OrderByDescending(x => x.Score)
        .ToList();

        var bestMatch = scoredRecords.First();

        return new SearchResult
        {
            MatchedRecord = bestMatch.Record,
            SimilarityScore = bestMatch.Score,
            IsMatchFound = bestMatch.Score > 0.1, // Minimum threshold
            SearchQuery = pdfResult.ExtractedText.Substring(0, Math.Min(100, pdfResult.ExtractedText.Length))
        };
    }

    /// <summary>
    /// Retrieves all records from the database
    /// </summary>
    private List<JobRecord> GetAllRecords()
    {
        var records = new List<JobRecord>();
        var tableName = GetFirstTableName();
        
        if (string.IsNullOrEmpty(tableName))
            return records;

        var query = $"SELECT * FROM [{tableName}]";
        
        using var command = new OleDbCommand(query, _connection);
        using var reader = command.ExecuteReader();
        
        // Get column names
        var schema = reader.GetSchemaTable();
        var columnNames = new List<string>();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            columnNames.Add(reader.GetName(i));
        }

        // Map columns to expected fields
        var customerColumn = FindBestColumnMatch(columnNames, new[] { "customer", "client", "name", "company", "cust" });
        var orderColumn = FindBestColumnMatch(columnNames, new[] { "order", "shop order", "so", "job", "work order", "wo", "job number" });
        var electricalColumn = FindBestColumnMatch(columnNames, new[] { "electrical", "elec", "properties", "specs", "specifications", "details", "requirements", "voltage", "power" });
        var descriptionColumn = FindBestColumnMatch(columnNames, new[] { "description", "desc", "details", "notes", "comments" });
        var idColumn = FindBestColumnMatch(columnNames, new[] { "id", "key", "recordid", "jobid" });

        int id = 0;
        while (reader.Read())
        {
            var record = new JobRecord
            {
                Id = id++
            };

            // Try to get values from mapped columns
            if (!string.IsNullOrEmpty(customerColumn))
                record.CustomerName = GetStringValue(reader, customerColumn);
            
            if (!string.IsNullOrEmpty(orderColumn))
                record.ShopOrder = GetStringValue(reader, orderColumn);
            
            if (!string.IsNullOrEmpty(electricalColumn))
                record.ElectricalProperties = GetStringValue(reader, electricalColumn);
            else if (!string.IsNullOrEmpty(descriptionColumn))
                record.ElectricalProperties = GetStringValue(reader, descriptionColumn);
            
            if (!string.IsNullOrEmpty(descriptionColumn))
                record.Description = GetStringValue(reader, descriptionColumn);

            // If no specific columns found, concatenate all text fields
            if (string.IsNullOrEmpty(record.CustomerName) && 
                string.IsNullOrEmpty(record.ShopOrder) &&
                string.IsNullOrEmpty(record.ElectricalProperties))
            {
                var allText = new System.Text.StringBuilder();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var value = reader.GetValue(i)?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        allText.Append(value).Append(" ");
                    }
                }
                record.Description = allText.ToString().Trim();
                record.ElectricalProperties = record.Description;
            }

            records.Add(record);
        }

        return records;
    }

    /// <summary>
    /// Gets the first table name from the database
    /// </summary>
    private string? GetFirstTableName()
    {
        var schemaTable = _connection?.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        
        if (schemaTable == null || schemaTable.Rows.Count == 0)
            return null;

        foreach (DataRow row in schemaTable.Rows)
        {
            var tableType = row["TABLE_TYPE"].ToString();
            if (tableType == "TABLE")
            {
                return row["TABLE_NAME"].ToString();
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the best matching column name
    /// </summary>
    private string? FindBestColumnMatch(List<string> columns, string[] searchTerms)
    {
        foreach (var term in searchTerms)
        {
            var match = columns.FirstOrDefault(c => 
                c.Equals(term, StringComparison.OrdinalIgnoreCase) ||
                c.Replace(" ", "").Replace("_", "").Equals(term.Replace(" ", "").Replace("_", ""), StringComparison.OrdinalIgnoreCase));
            
            if (match != null)
                return match;
        }

        // Try partial matches
        foreach (var term in searchTerms)
        {
            var match = columns.FirstOrDefault(c => 
                c.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
            
            if (match != null)
                return match;
        }

        return null;
    }

    /// <summary>
    /// Safely gets a string value from the data reader
    /// </summary>
    private string GetStringValue(OleDbDataReader reader, string columnName)
    {
        try
        {
            var value = reader[columnName];
            return value?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Calculates a similarity score between PDF content and a job record
    /// </summary>
    private double CalculateSimilarityScore(PdfAnalysisResult pdfResult, JobRecord record)
    {
        double score = 0;
        var pdfText = pdfResult.ExtractedText.ToLowerInvariant();
        var pdfKeywords = pdfResult.Keywords;

        // Combine all record fields for comparison
        var recordText = $"{record.CustomerName} {record.ShopOrder} {record.ElectricalProperties} {record.Description}".ToLowerInvariant();
        var recordWords = recordText.Split(new[] { ' ', ', ', '.', ';', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

        // 1. Check for exact matches of identifiers (high weight)
        var pdfIdentifiers = ExtractIdentifiers(pdfText);
        var recordIdentifiers = ExtractIdentifiers(recordText);
        
        foreach (var pdfId in pdfIdentifiers)
        {
            foreach (var recordId in recordIdentifiers)
            {
                if (string.Equals(pdfId, recordId, StringComparison.OrdinalIgnoreCase))
                {
                    score += 0.5; // Strong match
                }
                else if (pdfId.Contains(recordId, StringComparison.OrdinalIgnoreCase) ||
                         recordId.Contains(pdfId, StringComparison.OrdinalIgnoreCase))
                {
                    score += 0.25; // Partial match
                }
            }
        }

        // 2. Keyword matching (medium weight)
        int keywordMatches = pdfKeywords.Count(k => recordText.Contains(k, StringComparison.OrdinalIgnoreCase));
        score += (keywordMatches / (double)Math.Max(pdfKeywords.Count, 1)) * 0.3;

        // 3. Word overlap (low weight)
        var commonWords = pdfKeywords.Intersect(recordWords, StringComparer.OrdinalIgnoreCase).Count();
        double wordOverlap = commonWords / (double)Math.Max(recordWords.Length, 1);
        score += wordOverlap * 0.2;

        // 4. Electrical term matching (bonus)
        var electricalTerms = new[] { "voltage", "current", "amp", "watt", "power", "circuit", "motor", "transformer" };
        int elecMatches = electricalTerms.Count(term => 
            pdfText.Contains(term) && recordText.Contains(term));
        score += (elecMatches / (double)electricalTerms.Length) * 0.1;

        return Math.Min(score, 1.0); // Cap at 1.0
    }

    /// <summary>
    /// Extracts potential identifiers from text
    /// </summary>
    private List<string> ExtractIdentifiers(string text)
    {
        var identifiers = new List<string>();
        
        // Pattern for alphanumeric codes (orders, job numbers, etc.)
        var pattern = @"[A-Z]{0,3}-?\d{3,}";
        var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
        
        foreach (Match match in matches)
        {
            identifiers.Add(match.Value);
        }

        return identifiers;
    }

    public void Dispose()
    {
        Disconnect();
    }
}