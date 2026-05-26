using InvoiceAgent.Services;
using InvoiceAgent.Models;

var builder = WebApplication.CreateBuilder(args);

// Load .env
var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
    foreach (var line in File.ReadAllLines(envPath))
        if (!string.IsNullOrWhiteSpace(line) && line.Contains('='))
        {
            var parts = line.Split('=', 2);
            Environment.SetEnvironmentVariable(parts[0].Trim(), parts[1].Trim());
        }

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<InvoiceStore>();
builder.Services.AddSingleton<PoStore>();
builder.Services.AddScoped<LlmService>();
builder.Services.AddScoped<ValidationService>();
builder.Services.AddScoped<ReconciliationService>();

builder.Services.AddCors(o => o.AddPolicy("AllowFrontend", p =>
    p.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:3000")
     .AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowFrontend");
app.MapControllers();
app.Run();