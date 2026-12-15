namespace Models.References.Inventory;

[BinarySerializable]
public class InventoryItemWithAmount
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public InventoryItemDescription description; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal InventoryItemDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public InventoryItemDescription description; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal InventoryItemDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <Amount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x18

	public int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InventoryItemDescription Description
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemWithAmount(Func<InventoryItemDescription> descriptionFunc, int amount) { }

	[CompilerGenerated]
	public int get_Amount() { }

	public InventoryItemDescription get_Description() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_DescriptionFunc() { }

	public static InventoryItemWithAmount New(InventoryItemDescription description, int amount) { }

	public static InventoryItemWithAmount New(InventoryItemDescription description) { }

}

