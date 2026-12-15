namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class EcuCarUpgradeReadAdapter : ICarUpgradeReadAdapter<EcuCarUpgradeDescription>
{

	public EcuCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<EcuCarUpgradeDescription> slotModel, EcuCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<EcuCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out EcuCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<EcuCarUpgradeDescription>& slotModel) { }

}

