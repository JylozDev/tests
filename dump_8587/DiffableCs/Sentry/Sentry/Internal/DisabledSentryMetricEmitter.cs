namespace Sentry.Internal;

internal sealed class DisabledSentryMetricEmitter : SentryMetricEmitter
{
	[CompilerGenerated]
	[Nullable(1)]
	private static readonly DisabledSentryMetricEmitter <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	internal static DisabledSentryMetricEmitter Instance
	{
		[CompilerGenerated]
		[NullableContext(1)]
		internal get { } //Length: 78
	}

	private static DisabledSentryMetricEmitter() { }

	internal DisabledSentryMetricEmitter() { }

	virtual void CaptureMetric(SentryMetricType type, string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	virtual void CaptureMetric(SentryMetricType type, string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	virtual void CaptureMetric(SentryMetric<T> metric) { }

	protected private virtual void Flush() { }

	[CompilerGenerated]
	[NullableContext(1)]
	internal static DisabledSentryMetricEmitter get_Instance() { }

}

