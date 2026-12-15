namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class HornCarUpgradeReadAdapter : ICarUpgradeReadAdapter<HornCarUpgradeDescription>
{

	public HornCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<HornCarUpgradeDescription> slotModel, HornCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<HornCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out HornCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<HornCarUpgradeDescription>& slotModel) { }

}

