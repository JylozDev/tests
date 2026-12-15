namespace Models.Utils.Collections.RandomSet;

public interface IRandomSetCollection
{

	public int Count
	{
		 get { } //Length: 0
	}

	public void Add(T item) { }

	public int get_Count() { }

	public T GetRandom() { }

	public void Remove(T item) { }

}

