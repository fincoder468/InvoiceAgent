namespace InvoiceAgent.Models;

public class LineItem
{
    public string Description { get; set; } = "";
    public decimal Qty { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ExtractedData
{
    public string VendorName { get; set; } = "";
    public string InvoiceNumber { get; set; } = "";
    public string InvoiceDate { get; set; } = "";
    public List<LineItem> LineItems { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "";
    public string PoReference { get; set; } = "";
}

public class Anomaly
{
    public string Type { get; set; } = "";
    public string Detail { get; set; } = "";
}

public class ReconciliationReport
{
    public string InvoiceId { get; set; } = "";
    public ExtractedData ExtractedData { get; set; } = new();
    public string ValidationStatus { get; set; } = "";
    public List<string> ValidationErrors { get; set; } = new();
    public string? MatchedPo { get; set; }
    public List<Anomaly> Anomalies { get; set; } = new();
    public string ReconciliationStatus { get; set; } = "";
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}