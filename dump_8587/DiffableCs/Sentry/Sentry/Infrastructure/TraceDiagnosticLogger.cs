namespace Sentry.Infrastructure;

public class TraceDiagnosticLogger : DiagnosticLogger
{

	public TraceDiagnosticLogger(SentryLevel minimalLevel) { }

	[NullableContext(1)]
	protected virtual void LogMessage(string message) { }

}

