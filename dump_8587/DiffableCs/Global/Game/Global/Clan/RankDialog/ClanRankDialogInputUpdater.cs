namespace Game.Global.Clan.RankDialog;

public class ClanRankDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private struct <OnConfirm>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanRankDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanRankDialogView _dialogView; //Field offset: 0x10
	private readonly ClanRankDialogModel _dialogModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x30
	private bool _isProgress; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x40

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanRankDialogInputUpdater(ClanRankDialogView dialogView, InputActions inputActions, ClanRankDialogModel dialogModel, GlobalModel globalModel, IRoomConnections roomConnections, ClanLocalization clanLocalization) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnConfirm>d__7))]
	private void OnConfirm() { }

}

