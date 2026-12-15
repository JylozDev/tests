namespace Models.Physics.Types;

public static class RigidBodyType
{
	public const int Static = 2; //Field offset: 0x0
	public const int ContainsIslandSourcesGroupId = 536870912; //Field offset: 0x0
	public const int ContainsAwakeGroupId = 134217728; //Field offset: 0x0
	public const int ContainsTerrainGroupId = 67108864; //Field offset: 0x0
	public const int ContainsConstraintPointersId = 33554432; //Field offset: 0x0
	public const int InternalDynamicType = 12; //Field offset: 0x0
	public const int InternalStaticType = 18; //Field offset: 0x0
	public const int DynamicFilter = 8; //Field offset: 0x0
	public const int PlayerFilter = 4; //Field offset: 0x0
	public const int ContainsChangedGroupId = 1073741824; //Field offset: 0x0
	public const int CoreTypeFilter = 30; //Field offset: 0x0
	[UserType]
	public const int DisabledGrenadeCollisions = 1024; //Field offset: 0x0
	[UserType]
	public const int DisabledImpact = 512; //Field offset: 0x0
	[UserType]
	public const int DisabledCollisions = 256; //Field offset: 0x0
	[UserType]
	public const int DisabledShots = 128; //Field offset: 0x0
	public const int IgnoreQueries = 32; //Field offset: 0x0
	public const int Kinematic = 16; //Field offset: 0x0
	public const int Dynamic = 8; //Field offset: 0x0
	public const int Player = 4; //Field offset: 0x0
	[UserType]
	public const int DisabledCollisionsExceptVehicles = 2048; //Field offset: 0x0
	public const int Used = -2147483648; //Field offset: 0x0

}

