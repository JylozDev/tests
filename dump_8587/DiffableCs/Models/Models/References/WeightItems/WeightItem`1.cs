namespace Models.References.WeightItems;

[BinarySerializable]
public class WeightItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public T item; //Field offset: 0x0

		public <>c__DisplayClass9_0() { }

		internal T <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <Weight>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Func<T> <ItemFunc>k__BackingField; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 37
	}

	public Func<T> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Weight
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public WeightItem`1(int weight, Func<T> itemFunc) { }

	public T get_Item() { }

	[CompilerGenerated]
	public Func<T> get_ItemFunc() { }

	[CompilerGenerated]
	public int get_Weight() { }

	public static WeightItem<T> New(int weight, T item) { }

}

