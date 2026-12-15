namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class PoliceRadioCarUpgradeReadAdapter : ICarUpgradeReadAdapter<PoliceRadioCarUpgradeDescription>
{

	public PoliceRadioCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<PoliceRadioCarUpgradeDescription> slotModel, PoliceRadioCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<PoliceRadioCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out PoliceRadioCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<PoliceRadioCarUpgradeDescription>& slotModel) { }

}

