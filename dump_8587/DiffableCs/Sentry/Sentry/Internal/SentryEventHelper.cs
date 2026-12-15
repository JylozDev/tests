namespace Sentry.Internal;

internal static class SentryEventHelper
{

	[NullableContext(1)]
	public static SentryEvent DoBeforeSend(SentryEvent event, SentryHint hint, SentryOptions options) { }

	[NullableContext(2)]
	public static SentryEvent ProcessEvent(SentryEvent evt, IEnumerable<ISentryEventProcessor> processors, SentryHint hint, SentryOptions options, DataCategory dataCategory) { }

}

