namespace Models.References.Cop;

[BinarySerializable]
public class PoliceBadgeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <InventoryItemFunc>k__BackingField; //Field offset: 0x20

	public InventoryItemDescription InventoryItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> InventoryItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PoliceBadgeDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc) { }

	public InventoryItemDescription get_InventoryItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_InventoryItemFunc() { }

}

