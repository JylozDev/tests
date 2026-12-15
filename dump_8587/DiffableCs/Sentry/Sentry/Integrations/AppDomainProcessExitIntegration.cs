namespace Sentry.Integrations;

internal class AppDomainProcessExitIntegration : ISdkIntegration, IDisposable
{
	[Nullable(1)]
	private readonly IAppDomain _appDomain; //Field offset: 0x10
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x18
	[Nullable(2)]
	private SentryOptions _options; //Field offset: 0x20

	[NullableContext(2)]
	public AppDomainProcessExitIntegration(IAppDomain appDomain = null) { }

	public override void Dispose() { }

	[NullableContext(1)]
	internal void HandleProcessExit(object sender, EventArgs e) { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions options) { }

}

