using PdfAnalysisTool.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace PdfAnalysisTool.Services;

/// <summary>
/// Service for analyzing PDF files and extracting relevant content
/// </summary>
public class PdfAnalyzer
{
    /// <summary>
    /// Analyzes a PDF file and extracts text content
    /// </summary>
    public PdfAnalysisResult AnalyzePdf(string filePath)
    {
        var result = new PdfAnalysisResult
        {
            FilePath = filePath,
            AnalysisDate = DateTime.Now
        };

        try
        {
            using var document = UglyToad.PdfPig.PdfDocument.Open(filePath);
            result.PageCount = document.NumberOfPages;

            var allText = new System.Text.StringBuilder();
            var keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var page in document.GetPages())
            {
                var pageText = page.Text;
                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    allText.AppendLine(pageText);
                    
                    // Extract keywords (words with 4+ characters, alphanumeric)
                    var words = Regex.Split(pageText, @"\W+")
                        .Where(w => w.Length >= 4 && Regex.IsMatch(w, @"^[a-zA-Z0-9]+$"))
                        .Select(w => w.ToLowerInvariant());
                    
                    foreach (var word in words)
                    {
                        keywords.Add(word);
                    }
                }
            }

            result.ExtractedText = allText.ToString();
            result.Keywords = keywords.ToList();
        }
        catch (Exception ex)
        {
            // If PDF parsing fails, try to extract filename as minimal info
            result.ExtractedText = System.IO.Path.GetFileNameWithoutExtension(filePath);
            result.Keywords = result.ExtractedText
                .Split(new[] { ' ', '_', '-', '.' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length >= 3)
                .Select(w => w.ToLowerInvariant())
                .ToList();
        }

        return result;
    }

    /// <summary>
    /// Extracts potential job identifiers from PDF content
    /// </summary>
    public List<string> ExtractJobIdentifiers(PdfAnalysisResult result)
    {
        var identifiers = new List<string>();
        var text = result.ExtractedText;

        // Look for common patterns like:
        // - Order numbers (ORD-XXXX, SO-XXXX, etc.)
        // - Customer references
        // - Job IDs
        
        var orderPatterns = new[]
        {
            @"(?:order|shop order|so|job|work)\s*[#:]?\s*([A-Z0-9\-]+)",
            @"([A-Z]{2,3}-?\d{4,})",
            @"(JOB\d+|WO\d+|SO\d+)"
        };

        foreach (var pattern in orderPatterns)
        {
            var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);
            foreach (Match match in matches)
            {
                if (match.Groups.Count > 1)
                {
                    identifiers.Add(match.Groups[1].Value.Trim());
                }
                else
                {
                    identifiers.Add(match.Value.Trim());
                }
            }
        }

        return identifiers.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Extracts electrical-related terms from the PDF content
    /// </summary>
    public List<string> ExtractElectricalTerms(PdfAnalysisResult result)
    {
        var electricalTerms = new List<string>();
        var text = result.ExtractedText.ToLowerInvariant();

        var electricalKeywords = new[]
        {
            "voltage", "current", "ampere", "amp", "watt", "wattage", "power",
            "resistance", "ohm", "frequency", "hz", "ac", "dc", "phase",
            "transformer", "circuit", "breaker", "wire", "cable", "conductor",
            "insulation", "ground", "neutral", "live", "switch", "outlet",
            "panel", "distribution", "load", "motor", "pump", "heater",
            "lighting", "fixture", "led", "fluorescent", "ballast",
            "conduit", "raceway", "junction", "box", "outlet", "receptacle",
            "switchgear", "mcc", "vfd", "drive", "control", "plc",
            "480v", "240v", "208v", "120v", "277v", "600v",
            "3-phase", "single-phase", "three-phase", "1-phase"
        };

        foreach (var term in electricalKeywords)
        {
            if (text.Contains(term))
            {
                electricalTerms.Add(term);
            }
        }

        // Also extract numeric patterns that might be specifications
        var specPattern = @"(\d+\s*(?:v|a|w|hz|kw|kva|hp))";
        var matches = Regex.Matches(text, specPattern);
        foreach (Match match in matches)
        {
            electricalTerms.Add(match.Value);
        }

        return electricalTerms.Distinct().ToList();
    }
}