using System.Diagnostics;

namespace IncidentChallenge.Api.Observability;

public sealed class ChallengeTelemetry : IDisposable
{
    public const string SourceName = "IncidentChallenge.Api.Checkout";
    public ActivitySource ActivitySource { get; } = new(SourceName);

    public void Dispose() => ActivitySource.Dispose();
}

