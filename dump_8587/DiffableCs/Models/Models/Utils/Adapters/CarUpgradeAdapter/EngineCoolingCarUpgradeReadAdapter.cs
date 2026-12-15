namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class EngineCoolingCarUpgradeReadAdapter : ICarUpgradeReadAdapter<EngineCoolingCarUpgradeDescription>
{

	public EngineCoolingCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<EngineCoolingCarUpgradeDescription> slotModel, EngineCoolingCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<EngineCoolingCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out EngineCoolingCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<EngineCoolingCarUpgradeDescription>& slotModel) { }

}

