namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class DynamicSamplingContext
{
	private readonly Dictionary<String, String> _items; //Field offset: 0x10

	public bool IsEmpty
	{
		 get { } //Length: 76
	}

	public IReadOnlyDictionary<String, String> Items
	{
		 get { } //Length: 5
	}

	private DynamicSamplingContext(Dictionary<String, String> items) { }

	[NullableContext(2)]
	private DynamicSamplingContext(SentryId traceId, string publicKey, Nullable<Boolean> sampled, Nullable<Double> sampleRate = null, Nullable<Double> sampleRand = null, string release = null, string environment = null, string transactionName = null, IReplaySession replaySession = null, string orgId = null) { }

	internal DynamicSamplingContext Clone() { }

	[NullableContext(2)]
	public static DynamicSamplingContext CreateFromBaggageHeader(BaggageHeader baggage, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromExternalPropagationContext(IExternalPropagationContext propagationContext, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromPropagationContext(SentryPropagationContext propagationContext, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromTransaction(TransactionTracer transaction, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext CreateFromUnsampledTransaction(UnsampledTransaction transaction, SentryOptions options, IReplaySession replaySession) { }

	public static DynamicSamplingContext Empty() { }

	public bool get_IsEmpty() { }

	public IReadOnlyDictionary<String, String> get_Items() { }

	[NullableContext(2)]
	public void SetReplayId(IReplaySession replaySession) { }

	public void SetSampleRate(double sampleRate) { }

	public BaggageHeader ToBaggageHeader() { }

}

