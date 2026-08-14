using System.Collections.Concurrent;

namespace IncidentChallenge.Api.Observability;

public sealed class ChallengeMetrics
{
    private const int MaxSamplesPerEndpoint = 1000;
    private readonly ConcurrentDictionary<string, EndpointSamples> _endpoints = new();

    public void Record(string endpoint, double durationMs, int statusCode)
    {
        var samples = _endpoints.GetOrAdd(endpoint, _ => new EndpointSamples());
        lock (samples)
        {
            samples.Requests++;
            if (statusCode >= 500)
                samples.Failures++;
            if (samples.Durations.Count == MaxSamplesPerEndpoint)
                samples.Durations.Dequeue();
            samples.Durations.Enqueue(durationMs);
        }
    }

    public object Snapshot() => _endpoints
        .OrderBy(item => item.Key)
        .Select(item =>
        {
            lock (item.Value)
            {
                var sorted = item.Value.Durations.Order().ToArray();
                return new
                {
                    endpoint = item.Key,
                    requests = item.Value.Requests,
                    failures = item.Value.Failures,
                    errorRatePercent = item.Value.Requests == 0
                        ? 0
                        : Math.Round(item.Value.Failures * 100d / item.Value.Requests, 2),
                    averageMs = sorted.Length == 0 ? 0 : Math.Round(sorted.Average(), 2),
                    p95Ms = Percentile(sorted, 0.95)
                };
            }
        })
        .ToArray();

    private static double Percentile(double[] sorted, double percentile)
    {
        if (sorted.Length == 0)
            return 0;
        var index = Math.Clamp((int)Math.Ceiling(sorted.Length * percentile) - 1, 0, sorted.Length - 1);
        return Math.Round(sorted[index], 2);
    }

    private sealed class EndpointSamples
    {
        public long Requests { get; set; }
        public long Failures { get; set; }
        public Queue<double> Durations { get; } = new();
    }
}

