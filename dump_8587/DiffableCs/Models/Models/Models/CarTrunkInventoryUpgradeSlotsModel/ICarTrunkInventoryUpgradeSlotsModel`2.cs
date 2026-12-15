namespace Models.Models.CarTrunkInventoryUpgradeSlotsModel;

[DefaultMember("Item")]
public interface ICarTrunkInventoryUpgradeSlotsModel : IEnumerable<IPrimitiveModel`1<TCarUpgradeDescription>>, IEnumerable
{

	public IPrimitiveModel<TCarUpgradeDescription> Item
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public IPrimitiveModel<TCarUpgradeDescription> get_Item(TCarUpgradeSlotDescription slotDescription) { }

	public bool IsEmpty() { }

	public void Set(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel) { }

	public void Swap(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel) { }

}

