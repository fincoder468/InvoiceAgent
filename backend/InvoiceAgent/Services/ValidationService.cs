using InvoiceAgent.Models;

namespace InvoiceAgent.Services;

public class ValidationService
{
    private static readonly HashSet<string> ValidCurrencies =
        new(StringComparer.OrdinalIgnoreCase) { "USD","EUR","GBP","JPY","CAD","AUD","CHF","CNY","INR" };

    public (bool IsValid, List<string> Errors) Validate(ExtractedData data)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(data.VendorName))
            errors.Add("vendor_name is required");
        if (string.IsNullOrWhiteSpace(data.InvoiceNumber))
            errors.Add("invoice_number is required");
        if (string.IsNullOrWhiteSpace(data.InvoiceDate))
            errors.Add("invoice_date is required");
        else if (!DateTime.TryParseExact(data.InvoiceDate, "yyyy-MM-dd",
            null, System.Globalization.DateTimeStyles.None, out _))
            errors.Add("invoice_date must be YYYY-MM-DD format");
        if (data.TotalAmount <= 0)
            errors.Add("total_amount must be greater than 0");
        if (string.IsNullOrWhiteSpace(data.Currency))
            errors.Add("currency is required");
        else if (!ValidCurrencies.Contains(data.Currency))
            errors.Add($"currency '{data.Currency}' is not a valid 3-letter ISO code");

        return (errors.Count == 0, errors);
    }
}