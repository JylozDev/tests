namespace Sentry.Internal;

internal class DelegateTransactionProcessor : ISentryTransactionProcessor
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly Func<SentryTransaction, SentryTransaction> _func; //Field offset: 0x10

	public DelegateTransactionProcessor(Func<SentryTransaction, SentryTransaction> func) { }

	[NullableContext(1)]
	public override SentryTransaction Process(SentryTransaction transaction) { }

}

