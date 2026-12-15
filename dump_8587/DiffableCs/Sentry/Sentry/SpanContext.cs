namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SpanContext : ITraceContext
{
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private string <Operation>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Description>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Nullable<SpanStatus> <Status>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Nullable<Boolean> <IsSampled>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Instrumenter <Instrumenter>k__BackingField; //Field offset: 0x54
	private string _origin; //Field offset: 0x58

	public override string Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public internal Instrumenter Instrumenter
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public override Nullable<Boolean> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(1)]
	public override string Operation
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public internal override string Origin
	{
		 get { } //Length: 5
		internal set { } //Length: 177
	}

	public override Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public override SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Nullable<SpanStatus> Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	[NullableContext(1)]
	public SpanContext(string operation, Nullable<SpanId> spanId = null, Nullable<SpanId> parentSpanId = null, Nullable<SentryId> traceId = null, string description = null, Nullable<SpanStatus> status = null, Nullable<Boolean> isSampled = null) { }

	[CompilerGenerated]
	public override string get_Description() { }

	[CompilerGenerated]
	public Instrumenter get_Instrumenter() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_Operation() { }

	public override string get_Origin() { }

	[CompilerGenerated]
	public override Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public override SpanId get_SpanId() { }

	[CompilerGenerated]
	public override Nullable<SpanStatus> get_Status() { }

	[CompilerGenerated]
	public override SentryId get_TraceId() { }

	[CompilerGenerated]
	internal void set_Instrumenter(Instrumenter value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Operation(string value) { }

	internal void set_Origin(string value) { }

}

