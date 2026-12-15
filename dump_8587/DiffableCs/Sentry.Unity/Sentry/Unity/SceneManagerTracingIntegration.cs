namespace Sentry.Unity;

internal class SceneManagerTracingIntegration : ISdkIntegration
{

	public SceneManagerTracingIntegration() { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

