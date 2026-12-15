namespace Game.Global.PlayerPrefsFile;

public class SavePlayerPrefsUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <WriteIntoStorage>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SavePlayerPrefsUpdater <>4__this; //Field offset: 0x28
		public IValue data; //Field offset: 0x30
		private TaskAwaiter<Maybe`1<Exception>> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _ioCooldownInSeconds = 10; //Field offset: 0x0
	private readonly ISerializedModel _playerPrefsModel; //Field offset: 0x10
	private readonly ValueFileStorage _localStorage; //Field offset: 0x18
	private float _cooldownEndTs; //Field offset: 0x20
	private bool _inProgress; //Field offset: 0x24

	public SavePlayerPrefsUpdater(PlayerPrefsModel playerPrefsModel, ValueFileStorage localStorage) { }

	public override void Update() { }

	[AsyncStateMachine(typeof(<WriteIntoStorage>d__7))]
	private void WriteIntoStorage(IValue data) { }

}

