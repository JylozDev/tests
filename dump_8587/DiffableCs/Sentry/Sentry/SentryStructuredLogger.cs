namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public abstract class SentryStructuredLogger
{

	 SentryStructuredLogger() { }

	abstract void CaptureLog(SentryLogLevel level, string template, Object[] parameters, Action<SentryLog> configureLog) { }

	protected private abstract void CaptureLog(SentryLog log) { }

	internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock) { }

	internal static SentryStructuredLogger Create(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	protected private abstract void Flush() { }

	public void LogDebug(Action<SentryLog> configureLog, string template, Object[] parameters) { }

	public void LogDebug(string template, Object[] parameters) { }

	public void LogError(string template, Object[] parameters) { }

	public void LogError(Action<SentryLog> configureLog, string template, Object[] parameters) { }

	public void LogFatal(string template, Object[] parameters) { }

	public void LogFatal(Action<SentryLog> configureLog, string template, Object[] parameters) { }

	public void LogInfo(string template, Object[] parameters) { }

	public void LogInfo(Action<SentryLog> configureLog, string template, Object[] parameters) { }

	public void LogTrace(string template, Object[] parameters) { }

	public void LogTrace(Action<SentryLog> configureLog, string template, Object[] parameters) { }

	public void LogWarning(string template, Object[] parameters) { }

	public void LogWarning(Action<SentryLog> configureLog, string template, Object[] parameters) { }

}

