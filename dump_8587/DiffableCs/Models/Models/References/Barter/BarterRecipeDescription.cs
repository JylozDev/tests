namespace Models.References.Barter;

[BinarySerializable]
public class BarterRecipeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<InventoryItemDescription, Int32>> <LazyItems>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ResultItemFunc>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<InventoryItemDescription, Int32> Items
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<InventoryItemDescription, Int32>> LazyItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryItemDescription ResultItem
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ResultItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BarterRecipeDescription(string id, int index, Lazy<IReadOnlyDictionary`2<InventoryItemDescription, Int32>> lazyItems, Func<InventoryItemDescription> resultItemFunc) { }

	public IReadOnlyDictionary<InventoryItemDescription, Int32> get_Items() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<InventoryItemDescription, Int32>> get_LazyItems() { }

	public InventoryItemDescription get_ResultItem() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ResultItemFunc() { }

}

