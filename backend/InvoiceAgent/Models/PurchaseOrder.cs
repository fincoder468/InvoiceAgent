namespace InvoiceAgent.Models;

public class PurchaseOrder
{
    public string PoNumber { get; set; } = "";
    public string VendorName { get; set; } = "";
    public string PoDate { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "";
    public string Status { get; set; } = "";
}