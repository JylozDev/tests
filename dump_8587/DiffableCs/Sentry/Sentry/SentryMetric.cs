namespace Sentry;

[DebuggerDisplay("SentryMetric \\{ Type = {Type}, Name = '{Name}', Value = {Value} \\}")]
[Nullable(0)]
[NullableContext(1)]
[RequiredMember]
public abstract class SentryMetric
{
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SentryMetricType <Type>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Nullable<SpanId> <SpanId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Unit>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SentryAttributes <Attributes>k__BackingField; //Field offset: 0x58

	internal SentryAttributes Attributes
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	[RequiredMember]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<SpanId> SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[RequiredMember]
	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[RequiredMember]
	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[RequiredMember]
	public SentryMetricType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Nullable(2)]
	public string Unit
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
	}

	internal abstract object Value
	{
		internal get { } //Length: 0
	}

	[SetsRequiredMembers]
	 SentryMetric(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, string name) { }

	internal static SentryMetric<T> Create(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string unit, ReadOnlySpan<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	internal static SentryMetric<T> Create(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string unit, IEnumerable<KeyValuePair`2<String, Object>> attributes, Scope scope) { }

	private static SentryMetric<T> CreateCore(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, T value, string unit, Scope scope) { }

	[CompilerGenerated]
	internal SentryAttributes get_Attributes() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_SpanId() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[CompilerGenerated]
	public SentryMetricType get_Type() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Unit() { }

	internal abstract object get_Value() { }

	[NullableContext(0)]
	private static bool IsSupported() { }

	internal static bool IsSupported(Type valueType) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_SpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	public void set_Timestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_TraceId(SentryId value) { }

	[CompilerGenerated]
	public void set_Type(SentryMetricType value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Unit(string value) { }

	public void SetAttribute(string key, TAttribute value) { }

	public bool TryGetAttribute(string key, out TAttribute value) { }

	[NullableContext(0)]
	public abstract bool TryGetValue(out TValue value) { }

	abstract void WriteMetricValueTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

	internal void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

