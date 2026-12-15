namespace Game.Battle.Trunk.Cargo;

public class KeyboardCargoSlotInputUpdater : UpdaterPoolItem, IUpdater
{
	private CargoInventorySlotView _slotView; //Field offset: 0x20
	private CargoInventorySlotModel _slotModel; //Field offset: 0x28
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x30
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x38
	private BecomeRobberNotificationModel _becomeRobberNotificationModel; //Field offset: 0x40
	private UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x48
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x50
	private BattleModel _battleModel; //Field offset: 0x58
	private CargoDescription _cargo; //Field offset: 0x60
	private bool _isSelectedForTooltip; //Field offset: 0x68
	private TooltipModel _tooltipModel; //Field offset: 0x70

	public KeyboardCargoSlotInputUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardCargoSlotInputUpdater Init(CargoInventorySlotView slotView, CargoInventorySlotModel slotModel, GlobalUISoundModel uiSoundModel, InventoryDialogModel inventoryDialogModel, BecomeRobberNotificationModel becomeRobberNotificationModel, UnavailableTargetActionsKeys unavailableKeys, PersonalNotificationModel personalNotificationModel, BattleModel battleModel) { }

	protected virtual void OnUpdate() { }

	private void TakeCargo() { }

	private void UpdateCargoTakeButton() { }

	private void UpdateCargoTooltipClose() { }

	private void UpdateCargoTooltipOpen() { }

}

