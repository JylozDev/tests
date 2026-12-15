namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
internal class SentryPropagationContext
{
	[CompilerGenerated]
	private readonly SentryId <TraceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SpanId <SpanId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Nullable<SpanId> <ParentSpanId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DynamicSamplingContext <DynamicSamplingContext>k__BackingField; //Field offset: 0x38

	public private DynamicSamplingContext DynamicSamplingContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<SpanId> ParentSpanId
	{
		[CompilerGenerated]
		 get { } //Length: 11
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

	internal SentryPropagationContext(SentryId traceId, SpanId parentSpanId, DynamicSamplingContext dynamicSamplingContext = null) { }

	public SentryPropagationContext() { }

	public SentryPropagationContext(SentryPropagationContext other) { }

	public static SentryPropagationContext CreateFromHeaders(IDiagnosticLogger logger, SentryTraceHeader traceHeader, BaggageHeader baggageHeader, IReplaySession replaySession) { }

	[CompilerGenerated]
	public DynamicSamplingContext get_DynamicSamplingContext() { }

	[CompilerGenerated]
	public Nullable<SpanId> get_ParentSpanId() { }

	[CompilerGenerated]
	public SpanId get_SpanId() { }

	[CompilerGenerated]
	public SentryId get_TraceId() { }

	[NullableContext(1)]
	public DynamicSamplingContext GetOrCreateDynamicSamplingContext(SentryOptions options, IReplaySession replaySession) { }

	[CompilerGenerated]
	private void set_DynamicSamplingContext(DynamicSamplingContext value) { }

}

