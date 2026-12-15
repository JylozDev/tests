namespace Framework.Replication.Clock;

public interface IReplicationClockControl : IReplicationClock
{

	public void Advance() { }

}

