namespace Models.Models.PhysicsEntitySubStepSnapshots;

public struct PhysicsEntitySubStepSnapshotsData
{
	public bool BodyTouchAnyBeforeSubTick; //Field offset: 0x0
	public Vector3 BodyPositionAfterSubTick; //Field offset: 0x4
	public Quaternion BodyOrientationAfterSubTick; //Field offset: 0x10
	public Vector3 BodyLinearVelocityAfterSubTick; //Field offset: 0x20
	public Vector3 BodyAngularVelocityAfterSubTick; //Field offset: 0x2C

}

