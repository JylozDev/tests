namespace Models.References.Car.CarTypes;

public class CarPhysics
{
	[CompilerGenerated]
	private readonly float <WheelBaseLength>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <WheelBaseWidth>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <WheelBaseOffsetZ>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <InertiaBoxShapeSize>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <Mass>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <Load>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Vector3 <GravityForce>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <CenterOfMassBiasAlongZ>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <CenterOfMassHeightOffset>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <DownForceCoefficient>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <InvMass>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol0>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol1>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Vector3 <LocalInvInertiaTensorCol2>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly Vector3 <CenterOfMassToPivotOffsetInLocalSpace>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Vector3 <PivotToCenterOfMassOffsetInLocalSpace>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly CompoundShape <ColliderShapeRelativeToCenterOfMass>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly CompoundShape <ColliderShapeRelativeToPivot>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxLocalPositionRelativeToCenterOfMass>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxLocalPositionRelativeToPivot>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private readonly Vector3 <BoundingBoxSize>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly float <BoundingSphereRadius>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly TransformHitBoxDescription <HitBox>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly CollidersDescription <GarageSlotColliders>k__BackingField; //Field offset: 0xC8

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 BoundingBoxLocalPositionRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public Vector3 BoundingBoxSize
	{
		[CompilerGenerated]
		 get { } //Length: 25
	}

	public float BoundingSphereRadius
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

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

	public Vector3 CenterOfMassToPivotOffsetInLocalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public CompoundShape ColliderShapeRelativeToCenterOfMass
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompoundShape ColliderShapeRelativeToPivot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float DownForceCoefficient
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CollidersDescription GarageSlotColliders
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Vector3 GravityForce
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public TransformHitBoxDescription HitBox
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public Vector3 PivotToCenterOfMassOffsetInLocalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 22
	}

	public float WheelBaseLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float WheelBaseOffsetZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float WheelBaseWidth
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarPhysics(CarWheelsBaseDescription wheelsBaseDescription, CarPhysicsDescription physicsDescription, VehicleCollidersDescription collidersDescription) { }

	private Vector3 CalculateCenterOfMassToPivotOffsetInLocalSpace() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxLocalPositionRelativeToCenterOfMass() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxLocalPositionRelativeToPivot() { }

	[CompilerGenerated]
	public Vector3 get_BoundingBoxSize() { }

	[CompilerGenerated]
	public float get_BoundingSphereRadius() { }

	[CompilerGenerated]
	public float get_CenterOfMassBiasAlongZ() { }

	[CompilerGenerated]
	public float get_CenterOfMassHeightOffset() { }

	[CompilerGenerated]
	public Vector3 get_CenterOfMassToPivotOffsetInLocalSpace() { }

	[CompilerGenerated]
	public CompoundShape get_ColliderShapeRelativeToCenterOfMass() { }

	[CompilerGenerated]
	public CompoundShape get_ColliderShapeRelativeToPivot() { }

	[CompilerGenerated]
	public float get_DownForceCoefficient() { }

	[CompilerGenerated]
	public CollidersDescription get_GarageSlotColliders() { }

	[CompilerGenerated]
	public Vector3 get_GravityForce() { }

	[CompilerGenerated]
	public TransformHitBoxDescription get_HitBox() { }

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

	[CompilerGenerated]
	public Vector3 get_PivotToCenterOfMassOffsetInLocalSpace() { }

	[CompilerGenerated]
	public float get_WheelBaseLength() { }

	[CompilerGenerated]
	public float get_WheelBaseOffsetZ() { }

	[CompilerGenerated]
	public float get_WheelBaseWidth() { }

}

