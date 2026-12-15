namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class MovementTimeline
{
	private readonly TimelineList<MovementData> _timeline; //Field offset: 0x10
	private long _lastDataTs; //Field offset: 0x18
	private bool _isExtrapolationLimited; //Field offset: 0x20
	private long _maxExtrapolationTime; //Field offset: 0x28

	public long LastTs
	{
		 get { } //Length: 124
	}

	public MovementTimeline() { }

	public MovementData Calculate(long ts, out bool isExtrapolate) { }

	public long get_LastTs() { }

	private void GetSuitableInterval(long ts, int count, out MovementData from, out MovementData to) { }

	public void Put(Vector3 position, long dt, long ts) { }

	public void PutExtrapolation(MovementData data) { }

	public void SafeClear(long relevantTs, int itemsToKeepInCollection = 2) { }

	public void SetMaxExtrapolationTime(long maxExtrapolationTime) { }

}

