namespace Game.Battle.Entities.CargoSeller;

public class CargoSellerTargetActions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public CargoSellerTargetActions <>4__this; //Field offset: 0x10
		public LocalizedString localizedString; //Field offset: 0x18
		public PersonalNotificationActionIds id; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <UnavailableAction>g__ShowNotification|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public CargoSellerTargetActions <>4__this; //Field offset: 0x10
		public ModalDialogData model; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal bool <OpenDialog>g__BuyingValidator|0() { }

		internal void <OpenDialog>g__ConfirmBuyingCargo|1() { }

	}

	[CompilerGenerated]
	private struct <BuyCargo>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CargoSellerTargetActions <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnections _roomConnections; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly LocationCargoSellerDescription _locationCargoSellerDescription; //Field offset: 0x28
	private readonly InputActions _inputActions; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x38
	private readonly BuyCargoLocalization _buyCargoLocalization; //Field offset: 0x40
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x48
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x50
	private bool _isRequesting; //Field offset: 0x58
	[CompilerGenerated]
	private readonly TargetAction <Buy>k__BackingField; //Field offset: 0x60

	public TargetAction Buy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoSellerTargetActions(IRoomConnections roomConnections, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, LocationCargoSellerDescription locationCargoSellerDescription, Text<Int64> tip, InputActions inputActions, GlobalLocalizationKeys globalLocalizationKeys) { }

	[CompilerGenerated]
	private void <TriggerAction>g__ShowDialog|12_0() { }

	[AsyncStateMachine(typeof(<BuyCargo>d__14))]
	private void BuyCargo() { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public TargetAction get_Buy() { }

	private void OpenDialog() { }

	private void TriggerAction() { }

	private void UnavailableAction(LocalizedString localizedString, PersonalNotificationActionIds id = 0) { }

}

