# OpenTelemetry + New Relic Sample

This repository contains a simple .NET web API project that demonstrates how to instrument an application with OpenTelemetry and export telemetry data, including metrics, to New Relic.

The sample is intended to help developers understand how to configure OpenTelemetry in a .NET application and send observability data to New Relic for monitoring and analysis.

You need a New Relic account to view the metrics. In the New Relic UI, go to APM & Services > Services > OpenTelemetry.

For more information, see the following resources:
- https://opentelemetry.io/docs/languages/dotnet/getting-started/
- https://opentelemetry.io/docs/languages/dotnet/exporters/
- https://docs.newrelic.com/docs/opentelemetry/best-practices/opentelemetry-otlp/

## Environment Variables

Set the following environment variables before running the application. Your new relic api key should be of INGEST-LICENSE type, you can create it in your new relic account:

```powershell
$env:NEW_RELIC_API_KEY = "<your-new-relic-license-key>"
$env:NEW_RELIC_OTLP_ENDPOINT = "https://otlp.<your-region>.nr-data.net:4318"
```

To build the Docker image, run:

```powershell
docker build -t ot-simple .                        
```

To run the container, pass the New Relic settings as runtime environment variables:

```powershell
docker run -e NEW_RELIC_API_KEY=your_key -e NEW_RELIC_OTLP_ENDPOINT=https://otlp.your-region.nr-data.net:4318 -p 8080:8080 <image-name>
```

and to test locally:

```powershell
curl http://localhost:8080/weatherforecast                        
```