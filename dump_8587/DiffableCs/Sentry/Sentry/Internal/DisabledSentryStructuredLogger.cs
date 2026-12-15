namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DisabledSentryStructuredLogger : SentryStructuredLogger
{
	[CompilerGenerated]
	private static readonly DisabledSentryStructuredLogger <Instance>k__BackingField; //Field offset: 0x0

	internal static DisabledSentryStructuredLogger Instance
	{
		[CompilerGenerated]
		internal get { } //Length: 78
	}

	private static DisabledSentryStructuredLogger() { }

	internal DisabledSentryStructuredLogger() { }

	virtual void CaptureLog(SentryLogLevel level, string template, Object[] parameters, Action<SentryLog> configureLog) { }

	protected private virtual void CaptureLog(SentryLog log) { }

	protected private virtual void Flush() { }

	[CompilerGenerated]
	internal static DisabledSentryStructuredLogger get_Instance() { }

}

