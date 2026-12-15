namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnityLogHandlerIntegration : ISdkIntegration, ILogHandler
{
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x10
	private SentryUnityOptions _options; //Field offset: 0x18
	private ILogHandler _unityLogHandler; //Field offset: 0x20

	public UnityLogHandlerIntegration() { }

	public override void LogException(Exception exception, object context) { }

	public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

	internal void ProcessException(Exception exception, object context) { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

