namespace Models.Utils.Collections;

public class WeightedList
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Item", "Weight"})]
	private readonly List<ValueTuple`2<T, Int32>> _list; //Field offset: 0x0
	private int _weightTotal; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 46
	}

	public WeightedList`1(int capacity = 30) { }

	[CompilerGenerated]
	private int <TryGetRandom>b__8_0(int i) { }

	public void Add(T item, int weight) { }

	public void Clear() { }

	public int get_Count() { }

	public void RemoveAt(int idx) { }

	public bool TryGetRandom(Random random, out T item, out int index) { }

}

