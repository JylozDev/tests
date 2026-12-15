namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class W3CTraceparentHeader
{
	internal const string HttpHeaderName = "traceparent"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Nullable<Boolean> <IsSampled>k__BackingField; //Field offset: 0x28

	public Nullable<Boolean> IsSampled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SpanId SpanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SentryId TraceId
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public W3CTraceparentHeader(SentryId traceId, SpanId spanId, Nullable<Boolean> isSampled) { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsSampled() { }

	[CompilerGenerated]
	public SpanId get_SpanId() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	public virtual string ToString() { }

}

