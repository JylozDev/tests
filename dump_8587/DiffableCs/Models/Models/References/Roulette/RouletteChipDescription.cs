namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteChipDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <Denomination>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public int Denomination
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteChipDescription(string id, int index, int denomination, Func<InventoryItemDescription> itemFunc) { }

	[CompilerGenerated]
	public int get_Denomination() { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

}

