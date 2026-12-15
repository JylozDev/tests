namespace Models.Utils.Collections.RandomSet;

public class RandomSetCollection : IRandomSetCollection<T>
{
	private readonly Dictionary<T, Int32> _indexes; //Field offset: 0x0
	private T[] _items; //Field offset: 0x0
	private readonly Random _random; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 46
	}

	public RandomSetCollection`1(int startCapacity) { }

	public override void Add(T item) { }

	public override int get_Count() { }

	public override T GetRandom() { }

	private void IncreaseCapacity() { }

	public override void Remove(T item) { }

}

