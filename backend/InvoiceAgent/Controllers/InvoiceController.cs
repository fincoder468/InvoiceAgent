using InvoiceAgent.Models;
using InvoiceAgent.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceAgent.Controllers;

[ApiController]
[Route("[controller]")]
public class InvoiceController(
    LlmService llm,
    ValidationService validator,
    ReconciliationService reconciler,
    InvoiceStore store,
    ILogger<InvoiceController> logger) : ControllerBase
{
    // POST /invoice/upload
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile? file, [FromForm] string? rawText)
    {
        string invoiceText;

        if (file != null)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            invoiceText = await reader.ReadToEndAsync();
        }
        else if (!string.IsNullOrWhiteSpace(rawText))
        {
            invoiceText = rawText;
        }
        else
        {
            return BadRequest(new { error = "Provide either a file or rawText" });
        }

        ExtractedData extracted;
        try
        {
            extracted = await llm.ExtractAsync(invoiceText);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "LLM extraction failed");
            return StatusCode(500, new { error = "LLM extraction failed", detail = ex.Message });
        }

        var (isValid, errors) = validator.Validate(extracted);
        if (!isValid)
            return UnprocessableEntity(new { errors });

        var invoiceId = Guid.NewGuid().ToString("N")[..8].ToUpper();
        var report = new ReconciliationReport
        {
            InvoiceId         = invoiceId,
            ExtractedData     = extracted,
            ValidationStatus  = "VALID",
            ReconciliationStatus = "PENDING"
        };

        store.Save(report);
        store.TrackInvoiceNumber(extracted.InvoiceNumber);

        logger.LogInformation("Invoice {Id} uploaded and extracted", invoiceId);
        return Ok(new { invoice_id = invoiceId, extracted_data = extracted });
    }

    // POST /invoice/reconcile/{invoiceId}
    [HttpPost("reconcile/{invoiceId}")]
    public IActionResult Reconcile(string invoiceId)
    {
        var report = store.Get(invoiceId);
        if (report == null)
            return NotFound(new { error = $"Invoice {invoiceId} not found" });

        try
        {
            var result = reconciler.Reconcile(invoiceId, report.ExtractedData);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Reconciliation failed for {Id}", invoiceId);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // GET /invoice/report/{invoiceId}
    [HttpGet("report/{invoiceId}")]
    public IActionResult GetReport(string invoiceId)
    {
        var report = store.Get(invoiceId);
        if (report == null)
            return NotFound(new { error = $"Invoice {invoiceId} not found" });
        return Ok(report);
    }

    // GET /invoice/all  (for the dashboard)
    [HttpGet("all")]
    public IActionResult GetAll() => Ok(store.GetAll());
}