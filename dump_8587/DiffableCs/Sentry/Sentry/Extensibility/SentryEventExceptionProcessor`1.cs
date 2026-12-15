namespace Sentry.Extensibility;

public abstract class SentryEventExceptionProcessor : ISentryEventExceptionProcessor
{

	protected SentryEventExceptionProcessor`1() { }

	[NullableContext(1)]
	public override void Process(Exception exception, SentryEvent sentryEvent) { }

	[NullableContext(1)]
	protected private abstract void ProcessException(TException exception, SentryEvent sentryEvent) { }

}

