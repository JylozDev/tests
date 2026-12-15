namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class RotationTimeline
{
	private readonly TimelineList<RotationData> _timeline; //Field offset: 0x10

	public long LastTs
	{
		 get { } //Length: 124
	}

	public RotationTimeline() { }

	public RotationData Calculate(long ts, long snapshotTimeInterval) { }

	private static long Clamp(long ts, long min, long max) { }

	public long get_LastTs() { }

	private void GetSuitableInterval(long ts, int count, out RotationData from, out RotationData to) { }

	public void PutLookDirection(Vector3 lookDirection, long ts) { }

	public void PutOrientation(Quaternion orientation, long ts) { }

	public void SafeClear(long relevantTs, int itemsToKeepInCollection = 2) { }

}

