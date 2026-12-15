namespace Models.Physics.Constraints.Data;

public struct DistanceNormalConstraintData
{
	public Vector3 PositionOffset; //Field offset: 0x0
	public Vector3 PlanePoint; //Field offset: 0xC
	public Vector3 PlaneNormal; //Field offset: 0x18
	public float Distance; //Field offset: 0x24
	public float ErrorCorrection; //Field offset: 0x28
	public PhysicsBodyId BodyId; //Field offset: 0x2C
	public int PrevBodyConstraint; //Field offset: 0x34
	public int NextBodyConstraint; //Field offset: 0x38

}

