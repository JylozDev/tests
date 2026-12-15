namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchConfig
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <OutputItemFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <BrokenCardFunc>k__BackingField; //Field offset: 0x18

	public InventoryItemDescription BrokenCard
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> BrokenCardFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription OutputItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> OutputItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int OutputItemStackSize
	{
		 get { } //Length: 45
	}

	public CryptoWorkbenchConfig(Func<InventoryItemDescription> outputItemFunc, Func<InventoryItemDescription> brokenCardFunc) { }

	public InventoryItemDescription get_BrokenCard() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_BrokenCardFunc() { }

	public InventoryItemDescription get_OutputItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_OutputItemFunc() { }

	public int get_OutputItemStackSize() { }

}

