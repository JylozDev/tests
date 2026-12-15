namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DefaultSentryStructuredLogger : SentryStructuredLogger, IDisposable
{
	private readonly IHub _hub; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	private readonly ISystemClock _clock; //Field offset: 0x20
	private readonly BatchProcessor<SentryLog> _batchProcessor; //Field offset: 0x28

	internal DefaultSentryStructuredLogger(IHub hub, SentryOptions options, ISystemClock clock, int batchCount, TimeSpan batchInterval) { }

	virtual void CaptureLog(SentryLogLevel level, string template, Object[] parameters, Action<SentryLog> configureLog) { }

	protected private virtual void CaptureLog(SentryLog log) { }

	public override void Dispose() { }

	protected private virtual void Flush() { }

}

