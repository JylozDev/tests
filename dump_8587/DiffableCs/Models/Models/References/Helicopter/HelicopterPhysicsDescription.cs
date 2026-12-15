namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterPhysicsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <Mass>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <InvMass>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Vector3 <InertiaBoxShapeSize>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol0>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol1>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol2>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly float <CenterOfMassOffsetY>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly float <Gravity>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly Vector3 <GravityForce>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly float <MaxLinearVelocity>k__BackingField; //Field offset: 0x6C

	public float CenterOfMassOffsetY
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Gravity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 GravityForce
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 InertiaBoxShapeSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float InvMass
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 LocalInvInertiaTensorCol0
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 LocalInvInertiaTensorCol1
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 LocalInvInertiaTensorCol2
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float Mass
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MaxLinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public HelicopterPhysicsDescription(string id, int index, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity) { }

	[CompilerGenerated]
	public float get_CenterOfMassOffsetY() { }

	[CompilerGenerated]
	public float get_Gravity() { }

	[CompilerGenerated]
	public Vector3 get_GravityForce() { }

	[CompilerGenerated]
	public Vector3 get_InertiaBoxShapeSize() { }

	[CompilerGenerated]
	public float get_InvMass() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol0() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol1() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol2() { }

	[CompilerGenerated]
	public float get_Mass() { }

	[CompilerGenerated]
	public float get_MaxLinearVelocity() { }

}

