using InvoiceAgent.Models;

namespace InvoiceAgent.Services;

public class InvoiceStore
{
    private readonly Dictionary<string, ReconciliationReport> _store = new();
    private readonly HashSet<string> _invoiceNumbers = new();

    public void Save(ReconciliationReport report) =>
        _store[report.InvoiceId] = report;

    public ReconciliationReport? Get(string id) =>
        _store.TryGetValue(id, out var r) ? r : null;

    public IEnumerable<ReconciliationReport> GetAll() => _store.Values;

    public bool InvoiceNumberExists(string number) =>
        _invoiceNumbers.Contains(number);

    public void TrackInvoiceNumber(string number) =>
        _invoiceNumbers.Add(number);

    public string? GetIdByInvoiceNumber(string number) =>
        _store.Values.FirstOrDefault(r =>
            r.ExtractedData.InvoiceNumber == number)?.InvoiceId;
}