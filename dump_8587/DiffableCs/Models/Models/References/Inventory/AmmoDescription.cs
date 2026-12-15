namespace Models.References.Inventory;

[BinarySerializable]
public class AmmoDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <BasePrice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemSellPriceModifier> <SellPriceModifierFunc>k__BackingField; //Field offset: 0x28

	public int BasePrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SellPrice
	{
		 get { } //Length: 61
	}

	public InventoryItemSellPriceModifier SellPriceModifier
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemSellPriceModifier> SellPriceModifierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AmmoDescription(string id, int index, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc) { }

	[CompilerGenerated]
	public int get_BasePrice() { }

	public int get_SellPrice() { }

	public InventoryItemSellPriceModifier get_SellPriceModifier() { }

	[CompilerGenerated]
	public Func<InventoryItemSellPriceModifier> get_SellPriceModifierFunc() { }

}

