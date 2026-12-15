namespace Game.Realm.BuySettlement;

public class BuySettlementInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <OnSettlementNameSubmit>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BuySettlementInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly BuySettlementDialogModel _buySettlementDialogModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BuySettlementView _view; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x28
	private readonly IRoomConnection _regionUserConnection; //Field offset: 0x30
	private bool _isInProgress; //Field offset: 0x38
	private readonly SettlementNameViewDescription _settlementNameViewDescription; //Field offset: 0x40
	private readonly ModalInputFieldModel _settlementNameInputField; //Field offset: 0x48
	private ModalDialogData _editSettlementDataModel; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x58

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public BuySettlementInputHandler(BuySettlementDialogModel buySettlementDialogModel, GlobalModel globalModel, BuySettlementView view, InputActions inputActions, IRoomConnections roomConnections, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, RealmModel realmModel, PointerButtonsItemModel itemsForTooltipModel, WhitespacesTrimInputValidator inputValidator) { }

	private void CloseDialog() { }

	private bool FinalValidator(string name, out IText error) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private bool NotifyValidator(string name, out IText error) { }

	private void OnBuy() { }

	[AsyncStateMachine(typeof(<OnSettlementNameSubmit>d__12))]
	private void OnSettlementNameSubmit() { }

}

