namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class SteeringRackCarUpgradeReadAdapter : ICarUpgradeReadAdapter<SteeringRackCarUpgradeDescription>
{

	public SteeringRackCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<SteeringRackCarUpgradeDescription> slotModel, SteeringRackCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<SteeringRackCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out SteeringRackCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<SteeringRackCarUpgradeDescription>& slotModel) { }

}

