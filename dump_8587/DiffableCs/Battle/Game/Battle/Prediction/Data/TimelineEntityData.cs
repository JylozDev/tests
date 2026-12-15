namespace Game.Battle.Prediction.Data;

public struct TimelineEntityData
{
	public int EntityId; //Field offset: 0x0
	public float MaxSpeed; //Field offset: 0x4
	public float Radius; //Field offset: 0x8
	public Vector3 Position; //Field offset: 0xC
	public TimelineTimeOffsetTargetModel TimeOffsetTarget; //Field offset: 0x18
	public TimelineTimeOffsetModel TimeOffset; //Field offset: 0x20
	public long LatestSnapshotStateTs; //Field offset: 0x28

}

