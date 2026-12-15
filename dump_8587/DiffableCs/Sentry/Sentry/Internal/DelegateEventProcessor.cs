namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class DelegateEventProcessor : ISentryEventProcessor
{
	private readonly Func<SentryEvent, SentryEvent> _func; //Field offset: 0x10

	public DelegateEventProcessor(Func<SentryEvent, SentryEvent> func) { }

	public override SentryEvent Process(SentryEvent event) { }

}

