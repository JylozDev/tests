namespace Game.Battle.ClanBattle;

public class ClanBattleInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <LeaveGvG>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanBattleInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnKickOut>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanBattleInputHandler <>4__this; //Field offset: 0x28
		public BattleCharacterSlotDescription characterSlot; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ScreenModel _clanBattleDialogModel; //Field offset: 0x10
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private bool _inProgress; //Field offset: 0x30
	private bool _inProgressLeave; //Field offset: 0x31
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

	public ClanBattleInputHandler(ClanBattleDialogView view, BattleActions inputActionsBattle, ScreenModel clanBattleDialogModel, ClientCharacterSlotsModel characterSlotsModel, IRoomConnections roomConnections, ClickableItemsModel<BattleCharacterSlotDescription> kickOutItems, GlobalUISoundModel uiSoundModel) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<LeaveGvG>d__13))]
	private void LeaveGvG() { }

	[AsyncStateMachine(typeof(<OnKickOut>d__14))]
	private void OnKickOut(BattleCharacterSlotDescription characterSlot) { }

}

