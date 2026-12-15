namespace Models.Models.CarTrunkInventoryUpgradeSlotsModel;

[DefaultMember("Item")]
public class CarTrunkInventoryUpgradeSlotsModel : ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription>, IEnumerable<IPrimitiveModel`1<TCarUpgradeDescription>>, IEnumerable
{
	private readonly Dictionary<TCarUpgradeSlotDescription, IPrimitiveModel`1<TCarUpgradeDescription>> _slots; //Field offset: 0x0

	public override IPrimitiveModel<TCarUpgradeDescription> Item
	{
		 get { } //Length: 45
	}

	public CarTrunkInventoryUpgradeSlotsModel`2(IReferenceMapData<TCarUpgradeSlotDescription, IPrimitiveData`1<TCarUpgradeDescription>> data) { }

	public override void Clear() { }

	public override IPrimitiveModel<TCarUpgradeDescription> get_Item(TCarUpgradeSlotDescription slotDescription) { }

	public override IEnumerator<IPrimitiveModel`1<TCarUpgradeDescription>> GetEnumerator() { }

	public override bool IsEmpty() { }

	public override void Set(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel) { }

	public override void Swap(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

