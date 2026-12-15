namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class AlarmCarUpgradeReadAdapter : ICarUpgradeReadAdapter<AlarmCarUpgradeDescription>
{

	public AlarmCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<AlarmCarUpgradeDescription> slotModel, AlarmCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<AlarmCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out AlarmCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<AlarmCarUpgradeDescription>& slotModel) { }

}

