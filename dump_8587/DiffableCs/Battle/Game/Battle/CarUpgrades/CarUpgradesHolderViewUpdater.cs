namespace Game.Battle.CarUpgrades;

public class CarUpgradesHolderViewUpdater : UpdaterPoolItem, IUpdater
{
	private CarUpgradesSlotsModel _upgradeSlots; //Field offset: 0x20
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x28
	private CarUpgradeDialogSlotView[] _uiSlots; //Field offset: 0x30

	public CarUpgradesHolderViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private static CarDescription GetCarDescription(IBattleEntitiesModel battleEntitiesModel, int vehicleId) { }

	public CarUpgradesHolderViewUpdater Init(IBattleEntitiesModel battleEntitiesModel, VehicleUpgradesDialogView uiView, int vehicleId, CarSkinViewDescriptions carSkinViewDescriptions, CarUpgradesSlotsModel upgradeSlots, InventoryItemViewDescriptions inventoryItemViewDescriptions, CarUpgradesHolderTypeDescription holderType) { }

	protected virtual void OnUpdate() { }

}

