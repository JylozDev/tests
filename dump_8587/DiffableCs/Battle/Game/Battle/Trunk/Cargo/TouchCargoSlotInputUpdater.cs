namespace Game.Battle.Trunk.Cargo;

public class TouchCargoSlotInputUpdater : UpdaterPoolItem, IUpdater
{
	private CargoInventorySlotView _slotView; //Field offset: 0x20
	private CargoInventorySlotModel _slotModel; //Field offset: 0x28
	private TooltipModel _tooltipModel; //Field offset: 0x30
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x40
	private BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x48
	private UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x50
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x58
	private BattleModel _battleModel; //Field offset: 0x60
	private CargoDescription _cargo; //Field offset: 0x68

	public TouchCargoSlotInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TouchCargoSlotInputUpdater Init(CargoInventorySlotView slotView, CargoInventorySlotModel slotModel, GlobalUISoundModel uiSoundModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel) { }

	protected virtual void OnUpdate() { }

	private void TakeCargo() { }

	private void UpdateCargoTakeButton() { }

	private void UpdateCargoTooltipOpen() { }

}

