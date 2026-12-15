namespace Sentry.Protocol.Metrics;

[Nullable(0)]
[NullableContext(1)]
internal class CodeLocations : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<MetricResourceIdentifier, SentryStackFrame>, String> <>9__5_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<MetricResourceIdentifier, SentryStackFrame>, SentryStackFrame> <>9__5_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <WriteTo>b__5_0(KeyValuePair<MetricResourceIdentifier, SentryStackFrame> kvp) { }

		[NullableContext(0)]
		internal SentryStackFrame <WriteTo>b__5_1(KeyValuePair<MetricResourceIdentifier, SentryStackFrame> kvp) { }

	}

	[CompilerGenerated]
	private long <timestamp>P; //Field offset: 0x10
	[CompilerGenerated]
	private IReadOnlyDictionary<MetricResourceIdentifier, SentryStackFrame> <locations>P; //Field offset: 0x18

	public long Timestamp
	{
		 get { } //Length: 5
	}

	public CodeLocations(long timestamp, IReadOnlyDictionary<MetricResourceIdentifier, SentryStackFrame> locations) { }

	public long get_Timestamp() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

