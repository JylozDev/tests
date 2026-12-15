namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal sealed class TraceGenerationIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Register>b__4_0(Scope scope) { }

	}

	private readonly ISceneManager _sceneManager; //Field offset: 0x10
	private readonly ISentryMonoBehaviour _sentryMonoBehaviour; //Field offset: 0x18

	public TraceGenerationIntegration(SentryMonoBehaviour sentryMonoBehaviour) { }

	internal TraceGenerationIntegration(ISentryMonoBehaviour sentryMonoBehaviour, ISceneManager sceneManager) { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

