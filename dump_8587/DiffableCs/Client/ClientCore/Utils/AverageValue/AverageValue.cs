namespace ClientCore.Utils.AverageValue;

public class AverageValue : IAverageValue
{
	private readonly INow _now; //Field offset: 0x10
	private readonly long _period; //Field offset: 0x18
	private long _sum; //Field offset: 0x20
	private readonly Queue<Int64> _tsQueue; //Field offset: 0x28
	private readonly Queue<Int64> _valuesQueue; //Field offset: 0x30

	private long Now
	{
		private get { } //Length: 76
	}

	public AverageValue(INow now, long period) { }

	public override void Add(long value) { }

	public override void Clear() { }

	private long get_Now() { }

	public override float GetDeviation(float average) { }

	private void RemoveOldValue() { }

	public override bool TryGetAverage(out float average) { }

	public override bool TryGetAverage(out float average, out int count) { }

}

