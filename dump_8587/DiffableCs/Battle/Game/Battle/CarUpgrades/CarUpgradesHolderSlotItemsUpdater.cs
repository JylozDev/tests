namespace Game.Battle.CarUpgrades;

public class CarUpgradesHolderSlotItemsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> _contexts; //Field offset: 0x20
	private readonly Dictionary<CarUpgradeDialogSlotView, CarUpgradeDescription> _descriptions; //Field offset: 0x28
	private InventoryModels _inventoryModels; //Field offset: 0x30
	private TooltipMiniModel _tooltipMiniModel; //Field offset: 0x38
	private TooltipModel _tooltipModel; //Field offset: 0x40

	public CarUpgradesHolderSlotItemsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CarUpgradesHolderSlotItemsUpdater Init(VehicleUpgradesDialogView uiView, Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> itemMoveContexts, InventoryModels inventoryModels, TooltipMiniModel tooltipMiniModel, TooltipModel tooltipModel, CarUpgradesHolderTypeDescription holderType) { }

	protected virtual void OnUpdate() { }

	private void UpdateState(CarUpgradeDialogSlotView slotView) { }

}

