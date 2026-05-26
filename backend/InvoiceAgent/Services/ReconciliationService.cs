using InvoiceAgent.Models;

namespace InvoiceAgent.Services;

public class ReconciliationService(PoStore poStore, InvoiceStore invoiceStore)
{
    public ReconciliationReport Reconcile(string invoiceId, ExtractedData data)
    {
        var report = invoiceStore.Get(invoiceId)
            ?? throw new KeyNotFoundException($"Invoice {invoiceId} not found");

        var anomalies = new List<Anomaly>();
        string? matchedPo = null;
        string status;

        // Duplicate check
        if (invoiceStore.InvoiceNumberExists(data.InvoiceNumber) &&
            invoiceStore.GetIdByInvoiceNumber(data.InvoiceNumber) != invoiceId)
        {
            var dupId = invoiceStore.GetIdByInvoiceNumber(data.InvoiceNumber);
            anomalies.Add(new Anomaly
            {
                Type   = "DUPLICATE_INVOICE",
                Detail = $"Invoice number {data.InvoiceNumber} already exists (id: {dupId})"
            });
        }

        // PO matching
        if (string.IsNullOrWhiteSpace(data.PoReference))
        {
            anomalies.Add(new Anomaly
            {
                Type   = "MISSING_PO_REFERENCE",
                Detail = "No PO reference provided on invoice"
            });
            status = "FAILED";
        }
        else
        {
            var po = poStore.FindByNumber(data.PoReference);
            if (po == null)
            {
                anomalies.Add(new Anomaly
                {
                    Type   = "UNMATCHED_PO_REFERENCE",
                    Detail = $"PO {data.PoReference} not found in system"
                });
                status = "FAILED";
            }
            else
            {
                matchedPo = po.PoNumber;
                var variance = Math.Abs(data.TotalAmount - po.TotalAmount) / po.TotalAmount * 100;
                if (variance > 5)
                    anomalies.Add(new Anomaly
                    {
                        Type   = "AMOUNT_VARIANCE",
                        Detail = $"Invoice amount {data.TotalAmount} differs from PO {po.TotalAmount} by {variance:F1}%"
                    });

                status = anomalies.Count == 0 ? "MATCHED" : "PARTIAL";
            }
        }

        report.MatchedPo              = matchedPo;
        report.Anomalies              = anomalies;
        report.ReconciliationStatus   = status;

        invoiceStore.Save(report);
        return report;
    }
}