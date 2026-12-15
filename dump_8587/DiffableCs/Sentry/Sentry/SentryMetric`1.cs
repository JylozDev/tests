namespace Sentry;

internal sealed class SentryMetric : SentryMetric
{
	private readonly T _value; //Field offset: 0x0

	[Nullable(1)]
	internal virtual object Value
	{
		[NullableContext(1)]
		internal get { } //Length: 168
	}

	[SetsRequiredMembers]
	internal SentryMetric`1(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, string name, T value) { }

	[NullableContext(1)]
	internal virtual object get_Value() { }

	public virtual bool TryGetValue(out TValue value) { }

	[NullableContext(1)]
	virtual void WriteMetricValueTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

