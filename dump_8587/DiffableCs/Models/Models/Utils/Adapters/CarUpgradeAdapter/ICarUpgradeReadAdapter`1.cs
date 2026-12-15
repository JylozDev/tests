namespace Models.Utils.Adapters.CarUpgradeAdapter;

public interface ICarUpgradeReadAdapter
{

	public bool CheckSwap(int entityId, IPrimitiveModel<T> slotModel, T upgradeDescription) { }

	public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<T> slotModel) { }

	public bool TryFromItem(InventoryItemDescription item, out T value) { }

	public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<T>& slotModel) { }

}

