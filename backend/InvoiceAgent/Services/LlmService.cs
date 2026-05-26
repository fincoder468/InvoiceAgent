using System.Net.Http.Headers;
using System.Text;
using InvoiceAgent.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InvoiceAgent.Services;

public class LlmService(IHttpClientFactory factory, ILogger<LlmService> logger, IConfiguration config)
{
    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";

    public async Task<ExtractedData> ExtractAsync(string invoiceText)
    {
        var apiKey = config["OpenAI:ApiKey"]
            ?? throw new InvalidOperationException("OpenAI:ApiKey not set in config");

        var prompt = $$"""
            Extract invoice data from the text below and return ONLY valid JSON with this exact structure:
            {
              "vendor_name": "",
              "invoice_number": "",
              "invoice_date": "YYYY-MM-DD",
              "line_items": [{"description":"","qty":0,"unit_price":0}],
              "total_amount": 0,
              "currency": "USD",
              "po_reference": ""
            }

            Invoice text:
            {{invoiceText}}
            """;

        var body = new
        {
            model = "gpt-4o",
            messages = new[]
            {
                new { role = "system", content = "You are an invoice data extraction assistant. Always respond with valid JSON only, no explanation, no markdown." },
                new { role = "user",   content = prompt }
            },
            max_tokens = 1024,
            temperature = 0
        };

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        var response = await client.PostAsync(ApiUrl,
            new StringContent(JsonConvert.SerializeObject(body),
                Encoding.UTF8, "application/json"));

        var raw = await response.Content.ReadAsStringAsync();
        logger.LogInformation("OpenAI raw response: {Raw}", raw);

        if (!response.IsSuccessStatusCode)
            throw new Exception($"OpenAI API error {response.StatusCode}: {raw}");

        var parsed  = JObject.Parse(raw);
        var content = parsed["choices"]?[0]?["message"]?["content"]?.ToString()
            ?? throw new Exception("Empty OpenAI response");

        // Strip markdown fences if present
        content = content.Replace("```json", "").Replace("```", "").Trim();

        var result = JObject.Parse(content);

        var extracted = new ExtractedData
        {
            VendorName    = result["vendor_name"]?.ToString() ?? "",
            InvoiceNumber = result["invoice_number"]?.ToString() ?? "",
            InvoiceDate   = result["invoice_date"]?.ToString() ?? "",
            TotalAmount   = decimal.TryParse(result["total_amount"]?.ToString(), out decimal amt) ? amt : 0,
            Currency      = result["currency"]?.ToString() ?? "",
            PoReference   = result["po_reference"]?.ToString() ?? ""
        };

        if (result["line_items"] is JArray items)
            foreach (var item in items)
                extracted.LineItems.Add(new LineItem
                {
                    Description = item["description"]?.ToString() ?? "",
                    Qty         = decimal.TryParse(item["qty"]?.ToString(),        out decimal q) ? q : 0,
                    UnitPrice   = decimal.TryParse(item["unit_price"]?.ToString(), out decimal p) ? p : 0
                });

        return extracted;
    }
}