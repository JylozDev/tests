namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeLootDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <StepsAmountFrom>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <StepsAmountTo>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <StepItemAmountFrom>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <StepItemAmountTo>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x30

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int StepItemAmountFrom
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StepItemAmountTo
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StepsAmountFrom
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StepsAmountTo
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LootNodeLootDescription(string id, int index, int stepsAmountFrom, int stepsAmountTo, Func<InventoryItemDescription> itemFunc, int stepItemAmountFrom, int stepItemAmountTo) { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	[CompilerGenerated]
	public int get_StepItemAmountFrom() { }

	[CompilerGenerated]
	public int get_StepItemAmountTo() { }

	[CompilerGenerated]
	public int get_StepsAmountFrom() { }

	[CompilerGenerated]
	public int get_StepsAmountTo() { }

}

