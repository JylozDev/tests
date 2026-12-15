namespace ClientCore.Utils.CountAverageValue;

public class CountAverageValue : ICountAverageValue
{
	private readonly int _count; //Field offset: 0x10
	private readonly Queue<Int64> _valuesQueue; //Field offset: 0x18
	private long _average; //Field offset: 0x20
	private long _sum; //Field offset: 0x28

	public override long Average
	{
		 get { } //Length: 5
	}

	public CountAverageValue(int count) { }

	public override void Add(long value) { }

	public override void Clear() { }

	public override long get_Average() { }

}

