namespace Models.Utils.Adapters.CarUpgradeAdapter;

public class TurbochargerCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TurbochargerCarUpgradeDescription>
{

	public TurbochargerCarUpgradeReadAdapter() { }

	public override bool CheckSwap(int entityId, IPrimitiveModel<TurbochargerCarUpgradeDescription> slotModel, TurbochargerCarUpgradeDescription upgradeDescription) { }

	public override bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TurbochargerCarUpgradeDescription> slotModel) { }

	public override bool TryFromItem(InventoryItemDescription item, out TurbochargerCarUpgradeDescription value) { }

	public override bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TurbochargerCarUpgradeDescription>& slotModel) { }

}

