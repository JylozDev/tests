namespace Sentry.Internal;

[NullableContext(1)]
internal interface IExternalPropagationContext
{

	[Nullable(2)]
	public DynamicSamplingContext DynamicSamplingContext
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public bool IsSampled
	{
		 get { } //Length: 0
	}

	public Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 0
	}

	public Nullable<Double> SampleRand
	{
		 get { } //Length: 0
	}

	public Nullable<Double> SampleRate
	{
		 get { } //Length: 0
	}

	public Nullable<SpanId> SpanId
	{
		 get { } //Length: 0
	}

	public Nullable<SentryId> TraceId
	{
		 get { } //Length: 0
	}

	[NullableContext(2)]
	public DynamicSamplingContext get_DynamicSamplingContext() { }

	public bool get_IsSampled() { }

	public Nullable<SpanId> get_ParentSpanId() { }

	public Nullable<Double> get_SampleRand() { }

	public Nullable<Double> get_SampleRate() { }

	public Nullable<SpanId> get_SpanId() { }

	public Nullable<SentryId> get_TraceId() { }

	public BaggageHeader GetBaggageHeader() { }

	public DynamicSamplingContext GetDynamicSamplingContext(SentryOptions options, IReplaySession replaySession) { }

	public IExternalPropagationContext Snapshot() { }

}

