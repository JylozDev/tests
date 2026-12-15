namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemSellPriceModifier : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <Modifier>k__BackingField; //Field offset: 0x20

	public float Modifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public InventoryItemSellPriceModifier(string id, int index, float modifier) { }

	[CompilerGenerated]
	public float get_Modifier() { }

	public int GetSellPrice(int basePrice) { }

}

