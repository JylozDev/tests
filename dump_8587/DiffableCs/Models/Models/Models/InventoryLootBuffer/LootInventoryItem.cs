namespace Models.Models.InventoryLootBuffer;

public class LootInventoryItem
{
	[CompilerGenerated]
	private InventoryItemDescription <Item>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <StackAmount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <AmmoOrArmor>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <Durability>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <CumulativePoints>k__BackingField; //Field offset: 0x24

	public private int AmmoOrArmor
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Durability
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private InventoryItemDescription Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int StackAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LootInventoryItem(InventoryItemDescription item, int stackAmount, int ammoOrArmor, int durability, int cumulativePoints) { }

	public void ChangeStackAmount(int amount) { }

	[CompilerGenerated]
	public int get_AmmoOrArmor() { }

	[CompilerGenerated]
	public int get_CumulativePoints() { }

	[CompilerGenerated]
	public int get_Durability() { }

	[CompilerGenerated]
	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public int get_StackAmount() { }

	[CompilerGenerated]
	private void set_AmmoOrArmor(int value) { }

	[CompilerGenerated]
	private void set_CumulativePoints(int value) { }

	[CompilerGenerated]
	private void set_Durability(int value) { }

	[CompilerGenerated]
	private void set_Item(InventoryItemDescription value) { }

	[CompilerGenerated]
	private void set_StackAmount(int value) { }

	public void Swap(LootInventoryItem inventoryItem) { }

}

