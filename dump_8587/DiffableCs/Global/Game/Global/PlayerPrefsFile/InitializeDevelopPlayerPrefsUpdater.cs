namespace Game.Global.PlayerPrefsFile;

public class InitializeDevelopPlayerPrefsUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <LoadPrefs>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ISerializedModel playerPrefsModel; //Field offset: 0x28
		public ValueFileStorage fileStorage; //Field offset: 0x30
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ConnectionState _connectionState; //Field offset: 0x18
	private readonly string _playerPrefsName; //Field offset: 0x20
	private IUpdater _updater; //Field offset: 0x28

	public InitializeDevelopPlayerPrefsUpdater(GlobalModel globalModel, ConnectionState connectionState, string playerPrefsName) { }

	[AsyncStateMachine(typeof(<LoadPrefs>d__6))]
	private void LoadPrefs(ISerializedModel playerPrefsModel, ValueFileStorage fileStorage) { }

	public override void Update() { }

}

