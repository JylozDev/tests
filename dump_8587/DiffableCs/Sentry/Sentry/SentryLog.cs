namespace Sentry;

[DebuggerDisplay("SentryLog \\{ Level = {Level}, Message = '{Message}' \\}")]
[Nullable(0)]
[NullableContext(1)]
[RequiredMember]
public sealed class SentryLog
{
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SentryLogLevel <Level>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Template>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
	private readonly ImmutableArray<KeyValuePair`2<String, Object>> <Parameters>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<SpanId> <SpanId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SentryAttributes <Attributes>k__BackingField; //Field offset: 0x60

	internal SentryAttributes Attributes
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	[RequiredMember]
	public SentryLogLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[RequiredMember]
	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
	public ImmutableArray<KeyValuePair`2<String, Object>> Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		 set { } //Length: 15
	}

	public Nullable<SpanId> SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Template
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 13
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

	[SetsRequiredMembers]
	internal SentryLog(DateTimeOffset timestamp, SentryId traceId, SentryLogLevel level, string message) { }

	[CompilerGenerated]
	internal SentryAttributes get_Attributes() { }

	[CompilerGenerated]
	public SentryLogLevel get_Level() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public ImmutableArray<KeyValuePair`2<String, Object>> get_Parameters() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_SpanId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Template() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[CompilerGenerated]
	public void set_Level(SentryLogLevel value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	public void set_Parameters(ImmutableArray<KeyValuePair`2<String, Object>> value) { }

	[CompilerGenerated]
	public void set_SpanId(Nullable<SpanId> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Template(string value) { }

	[CompilerGenerated]
	public void set_Timestamp(DateTimeOffset value) { }

	[CompilerGenerated]
	public void set_TraceId(SentryId value) { }

	public void SetAttribute(string key, object value) { }

	internal void SetDefaultAttributes(SentryOptions options, SdkVersion sdk) { }

	internal void SetOrigin(string origin) { }

	public bool TryGetAttribute(string key, out object value) { }

	internal void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

