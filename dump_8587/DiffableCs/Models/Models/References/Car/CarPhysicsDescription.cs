namespace Models.References.Car;

[BinarySerializable]
public class CarPhysicsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Vector3 <InertiaBoxShapeSize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <Mass>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <Gravity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <CenterOfMassBiasAlongZ>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <CenterOfMassHeightOffset>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <DownForceCoefficient>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <InvMass>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <Load>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly Vector3 <GravityForce>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol0>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol1>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol2>k__BackingField; //Field offset: 0x6C

	public float CenterOfMassBiasAlongZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CenterOfMassHeightOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DownForceCoefficient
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

	public float Load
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

	public CarPhysicsDescription(string id, int index, Vector3 inertiaBoxShapeSize, float mass, float gravity, float centerOfMassBiasAlongZ, float centerOfMassHeightOffset, float downForceCoefficient) { }

	[CompilerGenerated]
	public float get_CenterOfMassBiasAlongZ() { }

	[CompilerGenerated]
	public float get_CenterOfMassHeightOffset() { }

	[CompilerGenerated]
	public float get_DownForceCoefficient() { }

	[CompilerGenerated]
	public float get_Gravity() { }

	[CompilerGenerated]
	public Vector3 get_GravityForce() { }

	[CompilerGenerated]
	public Vector3 get_InertiaBoxShapeSize() { }

	[CompilerGenerated]
	public float get_InvMass() { }

	[CompilerGenerated]
	public float get_Load() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol0() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol1() { }

	[CompilerGenerated]
	public Vector3 get_LocalInvInertiaTensorCol2() { }

	[CompilerGenerated]
	public float get_Mass() { }

}

