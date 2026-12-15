namespace Game.Battle.EntityModel.Plot.RentDialog;

public class RentPlotInfoDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <SendBuyPlotMessage>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RentPlotInfoDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendMoveBaseMessage>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RentPlotInfoDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RentPlotDialogModel _dialogModel; //Field offset: 0x10
	private readonly InputActions _inputActions; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0x40
	private readonly LocationNotificationKeys _locationNotificationKeys; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private bool _isSendingMessage; //Field offset: 0x58
	private readonly CompositeButtonView _submitButton; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x68

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public RentPlotInfoDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, RentPlotDialogModel dialogModel, InputActions inputActions, RentPlotInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PointerButtonsItemModel itemsForTooltipModel, BattleScreenContent battleScreenContent) { }

	private void CloseDialog() { }

	private void CloseModalDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnRent() { }

	[AsyncStateMachine(typeof(<SendBuyPlotMessage>d__13))]
	private void SendBuyPlotMessage() { }

	[AsyncStateMachine(typeof(<SendMoveBaseMessage>d__14))]
	private void SendMoveBaseMessage() { }

}

