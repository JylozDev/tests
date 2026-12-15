namespace Sentry.Integrations;

internal class GlobalRootScopeIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public SentryOptions options; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(1)]
		internal void <Register>b__0(Scope scope) { }

	}


	public GlobalRootScopeIntegration() { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions options) { }

}

