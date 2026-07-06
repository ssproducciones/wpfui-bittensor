namespace PdfAnalysisTool.Models;

/// <summary>
/// Represents a job record from the Access database
/// </summary>
public class JobRecord
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ShopOrder { get; set; } = string.Empty;
    public string ElectricalProperties { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public double MatchScore { get; set; }

    public override string ToString()
    {
        return $"Customer: {CustomerName}, Shop Order: {ShopOrder}, Electrical Properties: {ElectricalProperties}";
    }
}

/// <summary>
/// PDF analysis result containing extracted text and metadata
/// </summary>
public class PdfAnalysisResult
{
    public string FilePath { get; set; } = string.Empty;
    public string ExtractedText { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public List<string> Keywords { get; set; } = new();
    public DateTime AnalysisDate { get; set; } = DateTime.Now;
}

/// <summary>
/// Search result containing the matched job record and similarity score
/// </summary>
public class SearchResult
{
    public JobRecord? MatchedRecord { get; set; }
    public double SimilarityScore { get; set; }
    public bool IsMatchFound { get; set; }
    public string SearchQuery { get; set; } = string.Empty;
}