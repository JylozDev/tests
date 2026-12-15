namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class UnityApplicationLoggingIntegration : ISdkIntegration
{
	private readonly IApplication _application; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	private ErrorTimeDebounce _errorTimeDebounce; //Field offset: 0x20
	private LogTimeDebounce _logTimeDebounce; //Field offset: 0x28
	private WarningTimeDebounce _warningTimeDebounce; //Field offset: 0x30
	private IHub _hub; //Field offset: 0x38
	private SentryUnityOptions _options; //Field offset: 0x40

	[NullableContext(2)]
	internal UnityApplicationLoggingIntegration(IApplication application = null, ISystemClock clock = null) { }

	private bool IsGettingDebounced(LogType logType) { }

	internal void OnLogMessageReceived(string message, string stacktrace, LogType logType) { }

	private void OnQuitting() { }

	private void ProcessBreadcrumbs(string message, LogType logType) { }

	private void ProcessError(string message, string stacktrace, LogType logType) { }

	private void ProcessStructuredLog(string message, LogType logType) { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

	private static BreadcrumbLevel ToBreadcrumbLevel(LogType logType) { }

	private static SentryLogLevel ToLogLevel(LogType logType) { }

}

