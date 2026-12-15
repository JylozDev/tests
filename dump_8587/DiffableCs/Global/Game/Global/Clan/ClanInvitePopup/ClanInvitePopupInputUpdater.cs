namespace Game.Global.Clan.ClanInvitePopup;

public class ClanInvitePopupInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private struct <OnCancel>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanInvitePopupInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSubmit>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanInvitePopupInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanInvitePopupModel _popupModel; //Field offset: 0x10
	private readonly IRoomConnections _roomConnections; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private bool _isProgress; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x38

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanInvitePopupInputUpdater(InputActions inputActions, ClanInvitePopupView dialogView, ClanInvitePopupModel popupModel, IRoomConnections roomConnections, GlobalModel globalModel, ClanLocalization clanLocalization) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<OnCancel>d__7))]
	private void OnCancel() { }

	[AsyncStateMachine(typeof(<OnSubmit>d__6))]
	private void OnSubmit() { }

}

