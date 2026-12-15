namespace Models.References;

[BinarySerializable]
public class InventoryItemsPrice
{
	[CompilerGenerated]
	private readonly IReadOnlyList<InventoryItemWithAmount> <Items>k__BackingField; //Field offset: 0x10

	public IReadOnlyList<InventoryItemWithAmount> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsPrice(IReadOnlyList<InventoryItemWithAmount> items) { }

	[CompilerGenerated]
	public IReadOnlyList<InventoryItemWithAmount> get_Items() { }

}

