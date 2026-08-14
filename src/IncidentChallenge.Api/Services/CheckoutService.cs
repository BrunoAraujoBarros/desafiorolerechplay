using System.Diagnostics;
using IncidentChallenge.Api.Observability;

namespace IncidentChallenge.Api.Services;

public sealed class CheckoutService(ChallengeTelemetry telemetry)
{
    private static readonly (string Name, int DelayMs)[] Steps =
    [
        ("validate-order", 35),
        ("reserve-stock", 70),
        ("authorize-payment", 110),
        ("persist-order", 55)
    ];

    public async Task ProcessAsync(string mode, CancellationToken ct)
    {
        using var root = telemetry.ActivitySource.StartActivity("checkout.process");
        var affectedIndex = mode == "success" ? -1 : Random.Shared.Next(Steps.Length);

        try
        {
            for (var index = 0; index < Steps.Length; index++)
            {
                var step = Steps[index];
                using var activity = telemetry.ActivitySource.StartActivity(step.Name);
                try
                {
                    await Task.Delay(step.DelayMs, ct);

                    if (index == affectedIndex && mode == "slow")
                    {
                        activity?.SetTag("challenge.slow", true);
                        await Task.Delay(1800, ct);
                    }

                    if (index == affectedIndex && mode == "error")
                    {
                        await Task.Delay(150, ct);
                        throw new CheckoutException("O checkout não pôde ser concluído.");
                    }

                    activity?.SetStatus(ActivityStatusCode.Ok);
                }
                catch (Exception ex)
                {
                    activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                    throw;
                }
            }

            root?.SetStatus(ActivityStatusCode.Ok);
        }
        catch (Exception ex)
        {
            root?.SetStatus(ActivityStatusCode.Error, ex.Message);
            throw;
        }
    }
}

public sealed class CheckoutException(string message) : Exception(message);
