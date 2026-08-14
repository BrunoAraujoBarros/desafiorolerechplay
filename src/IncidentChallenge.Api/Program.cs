using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using IncidentChallenge.Api.Data;
using IncidentChallenge.Api.Middleware;
using IncidentChallenge.Api.Observability;
using IncidentChallenge.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = false;
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss.fff ";
});

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Production Incident Challenge",
        Version = "v1",
        Description = "API propositalmente problemática para investigação de um incidente de produção. Preserve o contrato das respostas ao propor correções."
    });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "IncidentChallenge.Api.xml"));
});

builder.Services.AddDbContext<ChallengeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));
builder.Services.AddSingleton<ChallengeMetrics>();
builder.Services.AddSingleton<ChallengeTelemetry>();
builder.Services.AddScoped<CheckoutService>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("IncidentChallenge.Api"))
    .WithTracing(tracing => tracing
        .AddSource(ChallengeTelemetry.SourceName)
        .AddAspNetCoreInstrumentation(options => options.RecordException = true)
        .AddProcessor(new SimpleActivityExportProcessor(new ChallengeTraceExporter())));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "Production Incident Challenge";
    options.DisplayRequestDuration();
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
});

app.UseMiddleware<TraceHeaderMiddleware>();
app.UseMiddleware<RequestMetricsMiddleware>();
app.MapControllers();

app.Run();
