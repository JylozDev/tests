namespace ClientCore.Utils.CountAverageValue;

public interface ICountAverageValue
{

	public long Average
	{
		 get { } //Length: 0
	}

	public void Add(long value) { }

	public void Clear() { }

	public long get_Average() { }

}

