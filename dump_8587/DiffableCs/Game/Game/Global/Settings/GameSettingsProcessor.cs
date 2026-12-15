namespace Game.Global.Settings;

public static class GameSettingsProcessor
{
	[CompilerGenerated]
	private struct <Process>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GlobalModel globalModel; //Field offset: 0x20
		public GlobalScreenContent globalScreenContent; //Field offset: 0x28
		public BuiltInScreenContent builtInScreenContent; //Field offset: 0x30
		public InputActionAsset actionAsset; //Field offset: 0x38
		public SettingsModel settings; //Field offset: 0x40
		public String[] localeIdentifiers; //Field offset: 0x48
		public ValueFileStorage settingsDataStorage; //Field offset: 0x50
		public IRoomConnections roomConnections; //Field offset: 0x58
		private GameSetting <gameSetting>5__2; //Field offset: 0x60
		private YieldAwaiter <>u__1; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private static SettingsQualityDescription GetDefaultQuality(BuiltInScreenContent builtInScreenContent, DeviceId deviceId) { }

	[AsyncStateMachine(typeof(<Process>d__0))]
	public static Task Process(SettingsModel settings, String[] localeIdentifiers, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, ValueFileStorage settingsDataStorage, InputActionAsset actionAsset, IRoomConnections roomConnections) { }

}

