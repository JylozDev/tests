namespace Models.Physics.RigidBodies.Data;

public struct RigidBodyData
{
	public int Type; //Field offset: 0x0
	public bool Enabled; //Field offset: 0x4
	public int SleepCounter; //Field offset: 0x8
	public int SpatialStructId; //Field offset: 0xC
	public int SolverId; //Field offset: 0x10
	public int ChangedGroupId; //Field offset: 0x14
	public int IslandSourcesGroupId; //Field offset: 0x18
	public int AwakeGroupId; //Field offset: 0x1C
	public int TerrainGroupId; //Field offset: 0x20
	public int ConstraintPointersId; //Field offset: 0x24
	public ShapeType ShapeType; //Field offset: 0x28
	public int ShapeId; //Field offset: 0x2C
	public Vector3 Position; //Field offset: 0x30
	public Quaternion Orientation; //Field offset: 0x3C
	public float InvMass; //Field offset: 0x4C
	public Vector3 LocalInvInertiaTensorCol0; //Field offset: 0x50
	public Vector3 LocalInvInertiaTensorCol1; //Field offset: 0x5C
	public Vector3 LocalInvInertiaTensorCol2; //Field offset: 0x68
	public Vector3 LinearVelocity; //Field offset: 0x74
	public Vector3 AngularVelocity; //Field offset: 0x80
	public Vector3 LinearVelocityCorrection; //Field offset: 0x8C
	public Vector3 AngularVelocityCorrection; //Field offset: 0x98
	public bool ContainsWorldInvInertiaTensor; //Field offset: 0xA4
	public Vector3 WorldInvInertiaTensorCol0; //Field offset: 0xA8
	public Vector3 WorldInvInertiaTensorCol1; //Field offset: 0xB4
	public Vector3 WorldInvInertiaTensorCol2; //Field offset: 0xC0

}

