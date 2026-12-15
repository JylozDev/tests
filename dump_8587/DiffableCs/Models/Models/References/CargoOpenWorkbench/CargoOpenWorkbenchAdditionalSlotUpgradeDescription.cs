namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchAdditionalSlotUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x20

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchAdditionalSlotUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc) { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public InventoryItemDescription GetItem() { }

}

