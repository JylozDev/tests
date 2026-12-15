namespace Models.References;

[BinarySerializable]
public class InventoryItemsPriceDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly InventoryItemsPrice <ItemsPrice>k__BackingField; //Field offset: 0x20

	public InventoryItemsPrice ItemsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemsPriceDescription(string id, int index, InventoryItemsPrice itemsPrice) { }

	[CompilerGenerated]
	public InventoryItemsPrice get_ItemsPrice() { }

}

