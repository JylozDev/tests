namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
internal sealed class TraceMetric : ISentryJsonSerializable
{
	private readonly SentryMetric[] _items; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<SentryMetric> Items
	{
		 get { } //Length: 87
	}

	public int Length
	{
		 get { } //Length: 26
	}

	public TraceMetric(SentryMetric[] metrics) { }

	public ReadOnlySpan<SentryMetric> get_Items() { }

	public int get_Length() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

