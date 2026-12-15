namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class TrunkCargoInventoryCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TrunkCargoInventoryCarUpgradeDescription>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10

	public TrunkCargoInventoryCarUpgradeReadAdapter(WorldEntitiesModel worldEntitiesModel) { }

	private bool CheckReduceInventory(CargoInventoryModel cargoInventoryModel, int slotsCount) { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription> slotModel, TrunkCargoInventoryCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription> slotModel) { }

	private void GetInventory(int entityId, out CargoInventoryModel cargoInventoryModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out TrunkCargoInventoryCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription>& slotModel) { }

}

