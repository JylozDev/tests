namespace Models.References.Barter;

[BinarySerializable]
public class BarterTraderDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<BarterRecipeDescription>> <LazyBarterRecipeDescriptions>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<BarterRecipeDescription> BarterRecipeDescriptions
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<BarterRecipeDescription>> LazyBarterRecipeDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BarterTraderDescription(string id, int index, Lazy<IReadOnlyList`1<BarterRecipeDescription>> lazyBarterRecipeDescriptions) { }

	public IReadOnlyList<BarterRecipeDescription> get_BarterRecipeDescriptions() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<BarterRecipeDescription>> get_LazyBarterRecipeDescriptions() { }

}

