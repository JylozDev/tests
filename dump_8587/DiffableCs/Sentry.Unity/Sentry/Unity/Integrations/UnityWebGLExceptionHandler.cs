namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnityWebGLExceptionHandler : ISdkIntegration
{
	private readonly IApplication _application; //Field offset: 0x10
	private IHub _hub; //Field offset: 0x18
	private SentryUnityOptions _options; //Field offset: 0x20
	private ErrorTimeDebounce _errorTimeDebounce; //Field offset: 0x28

	[NullableContext(2)]
	internal UnityWebGLExceptionHandler(IApplication application = null) { }

	internal void OnLogMessageReceived(string message, string stacktrace, LogType logType) { }

	private void OnQuitting() { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

