namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class StartupTracingIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <AfterSceneLoad>b__23_0(Scope s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public ITransactionTracer runtimeStartTransaction; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal void <StartTracing>b__0(Scope scope) { }

	}

	private const string StartupTransactionOperation = "app.start"; //Field offset: 0x0
	private const string FirstSceneLoadSpanOperation = "runtime.init.firstscene"; //Field offset: 0x0
	private const string SplashScreenSpanOperation = "runtime.init.splashscreen"; //Field offset: 0x0
	private const string SubSystemSpanOperation = "runtime.init.subsystem"; //Field offset: 0x0
	private const string AfterAssembliesSpanOperation = "runtime.init.afterassemblies"; //Field offset: 0x0
	[Nullable(2)]
	internal static ISpan InitSpan; //Field offset: 0x0
	private const string StartupSpanOrigin = "auto.app.start.unity"; //Field offset: 0x0
	private const string StartupTransactionOrigin = "auto.app.start"; //Field offset: 0x0
	private const string InitSpanOperation = "runtime.init"; //Field offset: 0x0
	[Nullable(2)]
	internal static ISpan SubSystemRegistrationSpan; //Field offset: 0x8
	[Nullable(2)]
	internal static ISpan AfterAssembliesSpan; //Field offset: 0x10
	[Nullable(2)]
	internal static ISpan SplashScreenSpan; //Field offset: 0x18
	[Nullable(2)]
	internal static ISpan FirstSceneLoadSpan; //Field offset: 0x20
	internal static bool IsGameStartupFinished; //Field offset: 0x28
	internal static bool IsIntegrationRegistered; //Field offset: 0x29
	[Nullable(2)]
	private static IDiagnosticLogger Logger; //Field offset: 0x30
	[Nullable(2)]
	internal static IApplication Application; //Field offset: 0x38

	public StartupTracingIntegration() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	public static void AfterAssembliesLoaded() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	public static void AfterSceneLoad() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	public static void BeforeSceneLoad() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	public static void BeforeSplashScreen() { }

	internal static bool IsStartupTracingAllowed() { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

	public static void StartTracing() { }

}

