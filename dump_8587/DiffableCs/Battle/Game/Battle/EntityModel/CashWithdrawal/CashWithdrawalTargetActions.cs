namespace Game.Battle.EntityModel.CashWithdrawal;

public class CashWithdrawalTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public SliderCoinsInputFieldModel sliderInputFieldModel; //Field offset: 0x10
		public int maxCashInInventory; //Field offset: 0x18
		public CashWithdrawalTargetActions <>4__this; //Field offset: 0x20

		public <>c__DisplayClass21_0() { }

		internal void <OnCashWithdrawalAction>b__1() { }

		internal bool <OnCashWithdrawalAction>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public CashWithdrawalTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString invalidNotification; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass23_0() { }

		internal void <OnUnavailableAction>g__ShowNotification|0() { }

	}

	[CompilerGenerated]
	private struct <CashWithdrawalConfirm>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CashWithdrawalTargetActions <>4__this; //Field offset: 0x28
		public int cash; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly TargetAction <WithdrawalCashAction>k__BackingField; //Field offset: 0x10
	private readonly LocationCashWithdrawalDescription _cashWithdrawal; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x38
	private readonly InventoryKeys _inventoryKeys; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x58
	private readonly IRoomConnection _regionRoomConnection; //Field offset: 0x60
	private readonly INow _now; //Field offset: 0x68
	private readonly CashWithdrawalClientModel _cashWithdrawalModel; //Field offset: 0x70
	private readonly IInteractEntityModel _interactEntityModel; //Field offset: 0x78
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x80
	private bool _isRequesting; //Field offset: 0x88
	private bool _isDisposed; //Field offset: 0x89
	private bool _isConfirm; //Field offset: 0x8A

	public TargetAction WithdrawalCashAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashWithdrawalTargetActions(LocationCashWithdrawalDescription cashWithdrawal, GlobalModel globalModel, CashWithdrawalClientModel cashWithdrawalModel, GlobalLocalizationKeys globalLocalizationKeys, BattleScreenContent screenContent, IBattleEntitiesModel battleEntitiesModel, LocationEventModel locationEventModel, IRoomConnection regionRoomConnection, InputActions inputActions, IInteractEntityModel interactEntityModel, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__20_0() { }

	[CompilerGenerated]
	private void <OnCashWithdrawalAction>g__ShowDialog|21_0() { }

	[AsyncStateMachine(typeof(<CashWithdrawalConfirm>d__24))]
	private void CashWithdrawalConfirm(int cash) { }

	[CompilerGenerated]
	public TargetAction get_WithdrawalCashAction() { }

	private bool IsDialogValid() { }

	private void OnCashWithdrawalAction() { }

	private void OnClosedDialog() { }

	private void OnUnavailableAction(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

