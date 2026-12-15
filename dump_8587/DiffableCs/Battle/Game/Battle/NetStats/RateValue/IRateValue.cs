namespace Game.Battle.NetStats.RateValue;

public interface IRateValue
{

	public float PeriodRate
	{
		 get { } //Length: 0
	}

	public long TotalCount
	{
		 get { } //Length: 0
	}

	public void Add(long count) { }

	public float get_PeriodRate() { }

	public long get_TotalCount() { }

}

