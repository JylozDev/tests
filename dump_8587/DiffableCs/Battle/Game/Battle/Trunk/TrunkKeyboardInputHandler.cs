namespace Game.Battle.Trunk;

public class TrunkKeyboardInputHandler : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly IUpdater _baggageInputUpdater; //Field offset: 0x18
	private readonly IUpdater _cargoInputUpdater; //Field offset: 0x20
	private readonly KeyboardMouseTrunkDialogView _trunkDialogView; //Field offset: 0x28

	public TrunkKeyboardInputHandler(int entityId, TrunkModel trunkModel, KeyboardMouseTrunkDialogView trunkDialogView, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, BattleActions actions, BusySlotsModel busySlotsModel, IRevealContainerModel revealContainerModel, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, NotificationError notificationError, GlobalUISoundModel uiSoundModel, CargoInventoryModel cargoInventoryModel, BattleScreenContent battleScreenContent, PersonalNotificationModel notificationModel, TooltipMiniModel tooltipMiniModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

