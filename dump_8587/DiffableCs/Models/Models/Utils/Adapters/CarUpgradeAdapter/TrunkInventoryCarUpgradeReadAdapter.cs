namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class TrunkInventoryCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TrunkInventoryCarUpgradeDescription>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10

	public TrunkInventoryCarUpgradeReadAdapter(WorldEntitiesModel worldEntitiesModel) { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<TrunkInventoryCarUpgradeDescription> slotModel, TrunkInventoryCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TrunkInventoryCarUpgradeDescription> slotModel) { }

	private void GetInventory(int entityId, out IInventoryModel inventoryModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out TrunkInventoryCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TrunkInventoryCarUpgradeDescription>& slotModel) { }

}

