using Grpc.Core;
using Orchestrator.Api.Protos;

namespace Orchestrator.Api.Services;

public class FraudOrchestratorService : FraudOrchestrator.FraudOrchestratorBase
{
    private readonly RiskService.RiskServiceClient _riskClient;
    private readonly AnomalyService.AnomalyServiceClient _anomalyClient;

    public FraudOrchestratorService(
        RiskService.RiskServiceClient riskClient,
        AnomalyService.AnomalyServiceClient anomalyClient)
    {
        _riskClient = riskClient;
        _anomalyClient = anomalyClient;
    }

    public override async Task<TransactionResponse> EvaluateTransaction(
        TransactionRequest request,
        ServerCallContext context)
    {
        var riskTask = _riskClient.GetRiskScoreAsync(request).ResponseAsync;
        var anomalyTask = _anomalyClient.GetAnomalyScoreAsync(request).ResponseAsync;

        await Task.WhenAll(riskTask, anomalyTask);

        var riskScore = riskTask.Result.RiskScore;
        var anomalyScore = anomalyTask.Result.AnomalyScore;

        var finalScore = (riskScore + anomalyScore) / 2;

        var decision = finalScore switch
        {
            >= 80 => Decision.Block,
            >= 50 => Decision.Review,
            _ => Decision.Approve
        };

        return new TransactionResponse
        {
            RiskScore = riskScore,
            AnomalyScore = anomalyScore,
            FinalScore = finalScore,
            Decision = decision
        };
    }
}