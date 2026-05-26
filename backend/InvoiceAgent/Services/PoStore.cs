using InvoiceAgent.Models;

namespace InvoiceAgent.Services;

public class PoStore
{
    private readonly List<PurchaseOrder> _orders = new()
    {
        new() { PoNumber="PO-1001", VendorName="TechSupply Co.",    PoDate="2026-01-15", TotalAmount=12500.00m, Currency="USD", Status="OPEN" },
        new() { PoNumber="PO-1002", VendorName="CloudParts Ltd.",   PoDate="2026-02-10", TotalAmount=8750.50m,  Currency="USD", Status="OPEN" },
        new() { PoNumber="PO-1003", VendorName="DataEdge Pvt. Ltd.",PoDate="2026-03-01", TotalAmount=3200.00m,  Currency="USD", Status="OPEN" },
        new() { PoNumber="PO-1004", VendorName="NetworkPros Inc.",  PoDate="2026-03-20", TotalAmount=21000.00m, Currency="USD", Status="CLOSED" }
    };

    public PurchaseOrder? FindByNumber(string poNumber) =>
        _orders.FirstOrDefault(p =>
            p.PoNumber.Equals(poNumber, StringComparison.OrdinalIgnoreCase));
}