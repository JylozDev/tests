namespace Sentry.Internal;

[Extension]
internal static class TransactionExtensions
{

	[Extension]
	[NullableContext(1)]
	public static DynamicSamplingContext GetDynamicSamplingContext(ITransactionTracer transaction) { }

}

