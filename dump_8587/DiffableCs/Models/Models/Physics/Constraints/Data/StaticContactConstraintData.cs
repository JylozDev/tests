namespace Models.Physics.Constraints.Data;

public struct StaticContactConstraintData
{
	public Vector3 WorldOffsetA; //Field offset: 0x0
	public Vector3 WorldNormalOnB; //Field offset: 0xC
	public float Error; //Field offset: 0x18
	public float ErrorCorrection; //Field offset: 0x1C
	public float Restitution; //Field offset: 0x20
	public PhysicsBodyId BodyId; //Field offset: 0x24
	public int PrevBodyConstraint; //Field offset: 0x2C
	public int NextBodyConstraint; //Field offset: 0x30

}

