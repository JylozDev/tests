namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class DynamicSamplingContextExtensions
{

	[Extension]
	[NullableContext(2)]
	public static DynamicSamplingContext CreateDynamicSamplingContext(BaggageHeader baggage, IReplaySession replaySession = null) { }

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(TransactionTracer transaction, SentryOptions options, IReplaySession replaySession) { }

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(UnsampledTransaction transaction, SentryOptions options, IReplaySession replaySession) { }

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(SentryPropagationContext propagationContext, SentryOptions options, IReplaySession replaySession) { }

	[Extension]
	public static DynamicSamplingContext CreateDynamicSamplingContext(IExternalPropagationContext propagationContext, SentryOptions options, IReplaySession replaySession) { }

}

