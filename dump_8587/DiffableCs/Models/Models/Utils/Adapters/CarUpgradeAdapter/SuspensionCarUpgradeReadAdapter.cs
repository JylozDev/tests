namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class SuspensionCarUpgradeReadAdapter : ICarUpgradeReadAdapter<SuspensionCarUpgradeDescription>
{

	public SuspensionCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<SuspensionCarUpgradeDescription> slotModel, SuspensionCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<SuspensionCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out SuspensionCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<SuspensionCarUpgradeDescription>& slotModel) { }

}

