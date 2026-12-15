namespace Game.Battle.NetStats.RateValue;

public class RateValue : IRateValue
{
	private readonly INow _now; //Field offset: 0x10
	private readonly long _period; //Field offset: 0x18
	private long _totalCount; //Field offset: 0x20
	private long _periodSum; //Field offset: 0x28
	private readonly Queue<Int64> _tsQueue; //Field offset: 0x30
	private readonly Queue<Int64> _countsQueue; //Field offset: 0x38

	private long Now
	{
		private get { } //Length: 77
	}

	public override float PeriodRate
	{
		 get { } //Length: 330
	}

	public override long TotalCount
	{
		 get { } //Length: 5
	}

	public RateValue(INow now, long period) { }

	public override void Add(long count) { }

	private long get_Now() { }

	public override float get_PeriodRate() { }

	public override long get_TotalCount() { }

	private void RemoveOldValue() { }

}

