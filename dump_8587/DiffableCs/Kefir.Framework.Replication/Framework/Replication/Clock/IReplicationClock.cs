namespace Framework.Replication.Clock;

public interface IReplicationClock
{

	public int HistoryTicks
	{
		 get { } //Length: 0
	}

	public int Tick
	{
		 get { } //Length: 0
	}

	public int get_HistoryTicks() { }

	public int get_Tick() { }

}

