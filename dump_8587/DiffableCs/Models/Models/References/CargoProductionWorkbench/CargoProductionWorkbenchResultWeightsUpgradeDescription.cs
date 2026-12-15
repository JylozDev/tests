namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchResultWeightsUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> <SlotTypeFunc>k__BackingField; //Field offset: 0x28

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription SlotType
	{
		 get { } //Length: 37
	}

	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> SlotTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchResultWeightsUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> slotTypeFunc) { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription get_SlotType() { }

	[CompilerGenerated]
	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> get_SlotTypeFunc() { }

}

