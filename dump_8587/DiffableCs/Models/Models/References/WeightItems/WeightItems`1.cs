namespace Models.References.WeightItems;

[BinarySerializable]
public class WeightItems
{
	private readonly float _emptyProbability; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <EmptyWeight>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <WeightTotal>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyList<WeightItem`1<T>> <Items>k__BackingField; //Field offset: 0x0

	public int EmptyWeight
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<WeightItem`1<T>> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int WeightTotal
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public WeightItems`1(int emptyWeight, IReadOnlyList<WeightItem`1<T>> items) { }

	[CompilerGenerated]
	public int get_EmptyWeight() { }

	[CompilerGenerated]
	public IReadOnlyList<WeightItem`1<T>> get_Items() { }

	[CompilerGenerated]
	public int get_WeightTotal() { }

	public bool TryGetItem(Random random, out T item) { }

}

