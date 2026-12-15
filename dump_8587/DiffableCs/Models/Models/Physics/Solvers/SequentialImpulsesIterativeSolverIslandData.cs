namespace Models.Physics.Solvers;

public struct SequentialImpulsesIterativeSolverIslandData
{
	public int ContactsRawStartIndex; //Field offset: 0x0
	public int ContactsRawCount; //Field offset: 0x4
	public int StaticContactsRawStartIndex; //Field offset: 0x8
	public int StaticContactsRawCount; //Field offset: 0xC
	public int FrictionStaticContactsRawStartIndex; //Field offset: 0x10
	public int FrictionStaticContactsRawCount; //Field offset: 0x14
	public int DynamicContactsRawStartIndex; //Field offset: 0x18
	public int DynamicContactsRawCount; //Field offset: 0x1C
	public int DistanceNormalConstraintRawStartIndex; //Field offset: 0x20
	public int DistanceNormalConstraintRawCount; //Field offset: 0x24
	public int LinearVelocityLimitationConstraintRawStartIndex; //Field offset: 0x28
	public int LinearVelocityLimitationConstraintRawCount; //Field offset: 0x2C
	public int BodiesStartIndex; //Field offset: 0x30
	public int BodiesCount; //Field offset: 0x34
	public int ContactsStartIndex; //Field offset: 0x38
	public int ContactsCount; //Field offset: 0x3C
	public int StaticContactsStartIndex; //Field offset: 0x40
	public int StaticContactsCount; //Field offset: 0x44
	public int FrictionStaticContactsStartIndex; //Field offset: 0x48
	public int FrictionStaticContactsCount; //Field offset: 0x4C
	public int DynamicContactsStartIndex; //Field offset: 0x50
	public int DynamicContactsCount; //Field offset: 0x54
	public int JointsStartIndex; //Field offset: 0x58
	public int JointsCount; //Field offset: 0x5C

}

