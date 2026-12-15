namespace Models.Physics.Constraints.Data;

public struct LinearVelocityLimitationConstraintData
{
	public Vector3 Normal; //Field offset: 0x0
	public PhysicsBodyId BodyId; //Field offset: 0xC
	public int PrevBodyConstraint; //Field offset: 0x14
	public int NextBodyConstraint; //Field offset: 0x18

}

