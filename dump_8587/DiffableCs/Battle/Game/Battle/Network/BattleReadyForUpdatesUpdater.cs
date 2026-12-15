namespace Game.Battle.Network;

public class BattleReadyForUpdatesUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <SendReadyForUpdates>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BattleReadyForUpdatesUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnection _roomConnection; //Field offset: 0x10
	private readonly BattleReadyForUpdatesModel _readyForUpdatesModel; //Field offset: 0x18
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x20
	private readonly LoadingModel _loadingModel; //Field offset: 0x28
	private readonly ReadyForUpdatesMessage _message; //Field offset: 0x30
	private bool _wasSend; //Field offset: 0x38
	private long _sendDataTickIndex; //Field offset: 0x40

	public BattleReadyForUpdatesUpdater(IRoomConnection roomConnection, BattleReadyForUpdatesModel readyForUpdatesModel, IDataTickModel dataTickModel, LoadingModel loadingModel) { }

	private bool IsReadyForUpdates() { }

	private static bool IsTimeout(IValue reason) { }

	private bool IsUpdateAppliedAfterSend() { }

	[AsyncStateMachine(typeof(<SendReadyForUpdates>d__11))]
	private void SendReadyForUpdates() { }

	public override void Update() { }

}

