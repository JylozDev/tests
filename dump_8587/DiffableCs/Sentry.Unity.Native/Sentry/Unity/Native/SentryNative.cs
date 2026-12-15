namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(1)]
public static class SentryNative
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Configure>b__5_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public bool crashedLastRun; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <Configure>b__1() { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Action <0>__AppHangHeartbeat; //Field offset: 0x0

	}

	private static readonly Dictionary<String, Boolean> PerDirectoryCrashInfo; //Field offset: 0x0
	private static bool ShouldReinstallBackend; //Field offset: 0x8
	[Nullable(2)]
	private static IDiagnosticLogger Logger; //Field offset: 0x10
	[Nullable(2)]
	private static Action OnQuitting; //Field offset: 0x18

	private static SentryNative() { }

	public static void Configure(SentryUnityOptions options) { }

	internal static void Configure(SentryUnityOptions options, RuntimePlatform platform) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void ReinstallBackend() { }

}

