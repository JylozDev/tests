namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class TraceIgnoreStatusCodeTransactionProcessor : ISentryTransactionProcessor
{
	private readonly SentryOptions _options; //Field offset: 0x10

	public TraceIgnoreStatusCodeTransactionProcessor(SentryOptions options) { }

	public override SentryTransaction Process(SentryTransaction transaction) { }

}

