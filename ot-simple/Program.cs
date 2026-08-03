using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Exporter;

var builder = WebApplication.CreateBuilder(args);

// you can give any service name you want
var serviceName = builder.Environment.ApplicationName;
//this should be your new relic api key of INGEST-LICENSE type, you can create it in your new relic account
var apiKey = Environment.GetEnvironmentVariable("NEW_RELIC_API_KEY");
//this should be your new relic otlp endpoint, you can find it in your new relic account
//for example, it can be "https://otlp.nr-data.net:4317" or "https://otlp.eu01.nr-data.net:4317" depending on your region
var otlpEndpoint = Environment.GetEnvironmentVariable("NEW_RELIC_OTLP_ENDPOINT");

builder.Logging.AddOpenTelemetry(options =>
{
    options
        .SetResourceBuilder(
            ResourceBuilder.CreateDefault()
                .AddService(serviceName))
        .AddConsoleExporter();
});
builder.Services.AddOpenTelemetry()
      .ConfigureResource(resource => resource.AddService(serviceName))
      .WithTracing(tracing => tracing
          .AddAspNetCoreInstrumentation()
          .AddHttpClientInstrumentation()

          .AddConsoleExporter()
          .AddOtlpExporter(OtlpExporter(apiKey, otlpEndpoint)))
      .WithMetrics(metrics => metrics
          .AddAspNetCoreInstrumentation()
          .AddHttpClientInstrumentation()
          .AddRuntimeInstrumentation()
          .AddConsoleExporter()
          .AddOtlpExporter(OtlpExporter(apiKey, otlpEndpoint)));
          
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

static Action<OtlpExporterOptions> OtlpExporter(string? apiKey, string? otlpEndpoint)
{
    return options =>
    {
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            options.Endpoint = new Uri($"{otlpEndpoint.TrimEnd('/')}/v1/metrics");
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.Headers = $"api-key={apiKey}";
        }
    };
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
