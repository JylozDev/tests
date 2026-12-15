namespace Game.Start;

public class BuiltInStartGameProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Process>b__9_0(Scope scope, string value) { }

	}

	[CompilerGenerated]
	private struct <Process>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<StartGameError, PreparedStartGameResult>> <>t__builder; //Field offset: 0x8
		public BuiltInStartGameProcessor <>4__this; //Field offset: 0x10
		private SettingsPreset <settingsPreset>5__2; //Field offset: 0x18
		private SettingsModel <settingsModel>5__3; //Field offset: 0x20
		private ValueFileStorage <settingsStorage>5__4; //Field offset: 0x28
		private bool <hasSavedSettings>5__5; //Field offset: 0x30
		private string <savedLocale>5__6; //Field offset: 0x38
		private GameConfig <gameConfig>5__7; //Field offset: 0x40
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x48
		private TaskAwaiter<IResourceLocator> <>u__2; //Field offset: 0x50
		private YieldAwaiter <>u__3; //Field offset: 0x58
		private TaskAwaiter <>u__4; //Field offset: 0x60
		private TaskAwaiter<Locale> <>u__5; //Field offset: 0x68
		private object <>u__6; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ViewContainer _viewContainer; //Field offset: 0x10
	private readonly InputDeviceResolver _inputDeviceResolver; //Field offset: 0x18
	private readonly BuiltInModel _builtInModel; //Field offset: 0x20
	private readonly IConfigProvider _configProvider; //Field offset: 0x28
	private readonly IReferencesProvider _referencesProvider; //Field offset: 0x30
	private readonly ProxyConfigProvider _proxyConfigProvider; //Field offset: 0x38
	private readonly IEosInitializer _eosInitializer; //Field offset: 0x40
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x48

	public BuiltInStartGameProcessor(BuiltInModel builtInModel, ViewContainer viewContainer, InputDeviceResolver inputDeviceResolver, IConfigProvider configProvider, IReferencesProvider referencesProvider, ProxyConfigProvider proxyConfigProvider, IEosInitializer eosInitializer, ISteamAdapter steamAdapter) { }

	private static void ApplyDefaultLocalizationSettings(SettingsModel settingsModel, Locale locale, bool isLocaleMissing) { }

	private static SettingsQualityDescription GetDefaultQuality(BuiltInScreenContent builtInScreenContent, DeviceId deviceId) { }

	[AsyncStateMachine(typeof(<Process>d__9))]
	public IAwaiter<IEither`2<StartGameError, PreparedStartGameResult>> Process() { }

}

