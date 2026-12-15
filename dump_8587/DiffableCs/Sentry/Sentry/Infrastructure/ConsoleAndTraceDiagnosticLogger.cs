namespace Sentry.Infrastructure;

public class ConsoleAndTraceDiagnosticLogger : DiagnosticLogger
{

	public ConsoleAndTraceDiagnosticLogger(SentryLevel minimalLevel) { }

	[NullableContext(1)]
	protected virtual void LogMessage(string message) { }

}

