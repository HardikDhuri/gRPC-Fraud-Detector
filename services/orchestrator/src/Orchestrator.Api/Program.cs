
using Orchestrator.Api.Protos;
using Orchestrator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

var riskServiceUrl = builder.Configuration["RISK_SERVICE_URL"];
var anomalyServiceUrl = builder.Configuration["ANOMALY_SERVICE_URL"];

builder.Services.AddGrpcClient<RiskService.RiskServiceClient>(options =>
{
    options.Address = new Uri(riskServiceUrl!);
});

builder.Services.AddGrpcClient<AnomalyService.AnomalyServiceClient>(options =>
{
    options.Address = new Uri(anomalyServiceUrl!);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<FraudOrchestratorService>();

app.MapGet("/status", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
