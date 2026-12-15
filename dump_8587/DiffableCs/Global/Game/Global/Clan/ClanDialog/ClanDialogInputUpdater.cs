namespace Game.Global.Clan.ClanDialog;

public class ClanDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public GlobalModel globalModel; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x10
		public ModalTransferCoinModel modalTransferCoinModel; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal void <OnTransferFinances>g__TransferCoins|0() { }

		internal bool <OnTransferFinances>g__TransferCoinsValidator|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x10
		public ClanMemberModel member; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <OnMakeALeader>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnClickAcceptRequest>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x28
		public int slot; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnClickDeclineRequest>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x28
		public int slot; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnLeaveConfirm>d__27 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnMakeLeaderConfirm>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x28
		public long memberPublicId; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnTransferCoins>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanDialogInputUpdater <>4__this; //Field offset: 0x28
		public ModalTransferCoinModel modalTransferCoinModel; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanDialogView _dialogView; //Field offset: 0x10
	private readonly InputActions _inputActions; //Field offset: 0x18
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x20
	private readonly GlobalModel _globalModel; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly IRoomConnections _roomConnections; //Field offset: 0x38
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x40
	private readonly CoinsAccessModel _coinsAccessModel; //Field offset: 0x48
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x50
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x58
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x60
	private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler; //Field offset: 0x68
	private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler; //Field offset: 0x70
	private bool _isProgress; //Field offset: 0x78

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 90
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanDialogInputUpdater(ClanDialogView dialogView, InputActions inputActions, ClanDialogModel dialogModel, GlobalModel globalModel, ClickableItemsModel<EnumValue`1<ClanMemberSlotDescription>> participantsClickableModel, ClickableListModel leaveClickableModel, ClickableItemsModel<Int32> requestAcceptsClickableModel, ClickableItemsModel<Int32> requestDeclinesClickableModel, ClickableItemsModel<EnumValue`1<ClanConquestObjectTypeDescription>> protectionsClickableModel, ClickableItemsModel<EnumValue`1<SectorDescription>> protectionsSectorsClickableModel, ClickableItemsModel<ProtectionContext> showdownsClickableModel, ClickableItemsModel<ProtectionContext> betsClickableModel, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, ICoinsReadonlyModel coinsModel, CoinsAccessModel coinsAccessModel, Func<Boolean> hasActiveVehicle, TextValidator validator) { }

	private bool CheckLeaveFromClan(out LocalizedString failReason) { }

	private void ClearParticipant() { }

	private void CloseOrAppointmentsOpen() { }

	private void CloseOrInfoOpen() { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private bool IsInputFieldFocused() { }

	private void OnAddToBlackList() { }

	[AsyncStateMachine(typeof(<OnClickAcceptRequest>d__30))]
	private void OnClickAcceptRequest(int slot) { }

	[AsyncStateMachine(typeof(<OnClickDeclineRequest>d__31))]
	private void OnClickDeclineRequest(int slot) { }

	private void OnClickParticipant(EnumValue<ClanMemberSlotDescription> slot) { }

	private void OnClose() { }

	private void OnEdit() { }

	private void OnInviteToParty() { }

	private void OnKickOut() { }

	private void OnLeave() { }

	[AsyncStateMachine(typeof(<OnLeaveConfirm>d__27))]
	private void OnLeaveConfirm() { }

	private void OnMakeALeader() { }

	[AsyncStateMachine(typeof(<OnMakeLeaderConfirm>d__22))]
	private void OnMakeLeaderConfirm(long memberPublicId) { }

	private void OnRemoveFromBlacklist() { }

	private void OnSetRights() { }

	[AsyncStateMachine(typeof(<OnTransferCoins>d__19))]
	private void OnTransferCoins(ModalTransferCoinModel modalTransferCoinModel) { }

	private void OnTransferFinances() { }

	private void OnWhisper() { }

}

