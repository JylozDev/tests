namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class NitroCarUpgradeReadAdapter : ICarUpgradeReadAdapter<NitroCarUpgradeDescription>
{

	public NitroCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<NitroCarUpgradeDescription> slotModel, NitroCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<NitroCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out NitroCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<NitroCarUpgradeDescription>& slotModel) { }

}

