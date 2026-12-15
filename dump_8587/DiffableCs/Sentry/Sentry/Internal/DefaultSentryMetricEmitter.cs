namespace Sentry.Internal;

internal sealed class DefaultSentryMetricEmitter : SentryMetricEmitter, IDisposable
{
	[Nullable(1)]
	private readonly IHub _hub; //Field offset: 0x10
	[Nullable(1)]
	private readonly SentryOptions _options; //Field offset: 0x18
	[Nullable(1)]
	private readonly ISystemClock _clock; //Field offset: 0x20
	[Nullable(1)]
	private readonly BatchProcessor<SentryMetric> _batchProcessor; //Field offset: 0x28

	[NullableContext(1)]
	internal DefaultSentryMetricEmitter(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	virtual void CaptureMetric(SentryMetricType type, string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	virtual void CaptureMetric(SentryMetricType type, string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	virtual void CaptureMetric(SentryMetric<T> metric) { }

	public override void Dispose() { }

	protected private virtual void Flush() { }

}

