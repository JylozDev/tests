namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class LowMemoryIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public LowMemoryIntegration <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IHub hub; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <Register>b__0() { }

	}

	private static readonly Dictionary<String, String> lowMemoryData; //Field offset: 0x0
	private IHub _hub; //Field offset: 0x10
	private IApplication _application; //Field offset: 0x18

	private static LowMemoryIntegration() { }

	[NullableContext(2)]
	public LowMemoryIntegration(IApplication application = null) { }

	public override void Register(IHub hub, SentryOptions options) { }

}

