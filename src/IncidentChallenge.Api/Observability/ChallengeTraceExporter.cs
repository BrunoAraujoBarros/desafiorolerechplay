using System.Diagnostics;
using OpenTelemetry;

namespace IncidentChallenge.Api.Observability;

public sealed class ChallengeTraceExporter : BaseExporter<Activity>
{
    private static readonly object ConsoleLock = new();
    private static readonly HashSet<ActivityTraceId> OpenTraces = [];

    public override ExportResult Export(in Batch<Activity> batch)
    {
        lock (ConsoleLock)
        {
            foreach (var activity in batch)
            {
                if (activity.Source.Name != ChallengeTelemetry.SourceName)
                    continue;

                if (OpenTraces.Add(activity.TraceId))
                    Console.WriteLine("\nINCIDENT TRACE: {0}", activity.TraceId);

                var status = activity.Status == ActivityStatusCode.Error
                    ? "ERROR"
                    : activity.GetTagItem("challenge.slow") is true ? "SLOW" : "OK";
                Console.WriteLine(
                    "  [{0,-5}] {1,-20} {2,7:F0} ms",
                    status,
                    activity.DisplayName,
                    activity.Duration.TotalMilliseconds);

                if (activity.DisplayName == "checkout.process")
                {
                    Console.WriteLine();
                    OpenTraces.Remove(activity.TraceId);
                }
            }
        }

        return ExportResult.Success;
    }
}

