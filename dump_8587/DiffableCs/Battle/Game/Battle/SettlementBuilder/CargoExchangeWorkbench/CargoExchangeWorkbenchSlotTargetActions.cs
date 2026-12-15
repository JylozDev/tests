namespace Game.Battle.SettlementBuilder.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchSlotTargetActions
{
	[CompilerGenerated]
	private struct <>c__DisplayClass26_0
	{
		public CargoExchangeWorkbenchSlotTargetActions <>4__this; //Field offset: 0x0
		public LocalizedString notification; //Field offset: 0x8
		public PersonalNotificationActionIds id; //Field offset: 0x10

	}

	private readonly int _slotEntityId; //Field offset: 0x10
	private readonly int _cargoExchangeWorkbenchEntityId; //Field offset: 0x14
	private readonly CargoExchangeWorkbenchSlotModel _slotModel; //Field offset: 0x18
	private readonly CargoExchangeWorkbenchViewDescriptions _workbenchViewDescriptions; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _notificationModel; //Field offset: 0x38
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x50
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x58
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x60
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x68
	private readonly SettlementModel _settlementModel; //Field offset: 0x70
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x78
	private readonly ClanModel _clanModel; //Field offset: 0x80
	private readonly INow _now; //Field offset: 0x88
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x90
	private readonly UpdaterPool _updaterPool; //Field offset: 0x98
	[CompilerGenerated]
	private readonly TargetAction <TakeAction>k__BackingField; //Field offset: 0xA0

	public TargetAction TakeAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoExchangeWorkbenchSlotTargetActions(int slotEntityId, GlobalModel globalModel, BattleModel battleModel, int cargoExchangeWorkbenchEntityId, CargoExchangeWorkbenchSlotModel slotModel, BattleScreenContent battleScreenContent, GlobalLocalizationKeys localizationKeys, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private void <TakeCargoAction>g__OnAttentionConfirm|23_0() { }

	[CompilerGenerated]
	private void <Unavailable>g__ShowNotification|26_0(ref <>c__DisplayClass26_0 unnamed_param_0) { }

	[CompilerGenerated]
	public TargetAction get_TakeAction() { }

	private static bool IsClanMemberOwnerOfPlotSlot(int entityId, ClanModel clanModel, WorldEntitiesModel worldEntitiesModel, SettlementModel settlementModel) { }

	private void TakeCargoAction() { }

	private void TakeCargoActionInternal(int slotEntityId) { }

	private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id) { }

}

