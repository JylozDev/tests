namespace Framework.Replication.Clock;

public class ReplicationClock : IReplicationClockControl, IReplicationClock
{
	private const int _noTick = 0; //Field offset: 0x0
	private readonly int _historyTicks; //Field offset: 0x10
	private int _tick; //Field offset: 0x14

	public override int HistoryTicks
	{
		 get { } //Length: 95
	}

	public override int Tick
	{
		 get { } //Length: 4
	}

	public ReplicationClock(int historyTicks) { }

	public override void Advance() { }

	public override int get_HistoryTicks() { }

	public override int get_Tick() { }

}

