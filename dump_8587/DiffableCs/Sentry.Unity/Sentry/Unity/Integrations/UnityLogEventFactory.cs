namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal static class UnityLogEventFactory
{

	public static SentryEvent CreateExceptionEvent(string message, string stackTrace, bool handled, SentryUnityOptions options) { }

	public static SentryEvent CreateMessageEvent(string message, string stackTrace, SentryLevel level, SentryUnityOptions options) { }

	private static SentryThread CreateThreadFromStackTrace(List<SentryStackFrame> frames) { }

}

