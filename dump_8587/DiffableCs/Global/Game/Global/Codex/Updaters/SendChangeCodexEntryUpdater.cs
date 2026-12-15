namespace Game.Global.Codex.Updaters;

public class SendChangeCodexEntryUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySendMessage>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SendChangeCodexEntryUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly CodexDialogModel _dialogModel; //Field offset: 0x18
	private readonly IRoomConnection _roomConnection; //Field offset: 0x20
	private CodexDescription _wasCodex; //Field offset: 0x28
	private bool _inProgress; //Field offset: 0x30

	public SendChangeCodexEntryUpdater(GlobalModel globalModel, IRoomConnection roomConnection) { }

	[AsyncStateMachine(typeof(<TrySendMessage>d__7))]
	private void TrySendMessage() { }

	public override void Update() { }

}

