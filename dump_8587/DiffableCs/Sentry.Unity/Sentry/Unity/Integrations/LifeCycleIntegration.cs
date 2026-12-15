namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class LifeCycleIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public IHub hub; //Field offset: 0x10
		[Nullable(0)]
		public LifeCycleIntegration <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <Register>b__0() { }

		internal void <Register>b__1() { }

	}

	private static readonly Dictionary<String, String> ForegroundData; //Field offset: 0x0
	private static readonly Dictionary<String, String> BackgroundData; //Field offset: 0x8
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x10
	private SentryUnityOptions _options; //Field offset: 0x18
	private readonly SentryMonoBehaviour _sentryMonoBehaviour; //Field offset: 0x20
	private readonly IApplication _application; //Field offset: 0x28

	private static LifeCycleIntegration() { }

	public LifeCycleIntegration(SentryMonoBehaviour sentryMonoBehaviour, IApplication application = null) { }

	private void OnQuitting() { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

