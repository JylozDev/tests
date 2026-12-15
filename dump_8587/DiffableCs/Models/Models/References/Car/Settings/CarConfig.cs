namespace Models.References.Car.Settings;

[BinarySerializable]
public class CarConfig
{
	[CompilerGenerated]
	private readonly float <SuspensionLimitAllowedPenetration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <SuspensionLimitErrorCorrection>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <SuspensionLimitRestitution>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <MaxAngleFromWheelsToGroundSurfaceInDegree>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <LargeSlopeGroundSurfaceAngleInDegree>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <MaxAngleFromWheelsToGroundSurfaceCos>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <LargeSlopeGroundSurfaceAngleCos>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <TakeLargeSlopeAsGround>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly long <DisableSirenDelay>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionVerticalFrictionVerticalDotLimit>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionEdgesFrictionVerticalDotSoftLimit>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionEdgesFrictionVerticalDotHardLimit>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionEdgesFrictionHorizontalDotHardLimit>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <EnvironmentCollisionFlipFrictionVerticalDotLimit>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<Byte, Single> <WheelsFrictionStiffnessModifiersBySurfaceType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly float <DeathFromWaterOffsetY>k__BackingField; //Field offset: 0x58

	public float DeathFromWaterOffsetY
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long DisableSirenDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float EnvironmentCollisionEdgesFrictionHorizontalDotHardLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnvironmentCollisionEdgesFrictionVerticalDotHardLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnvironmentCollisionEdgesFrictionVerticalDotSoftLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnvironmentCollisionFlipFrictionVerticalDotLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float EnvironmentCollisionVerticalFrictionVerticalDotLimit
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LargeSlopeGroundSurfaceAngleCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float LargeSlopeGroundSurfaceAngleInDegree
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MaxAngleFromWheelsToGroundSurfaceCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MaxAngleFromWheelsToGroundSurfaceInDegree
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionLimitAllowedPenetration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionLimitErrorCorrection
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SuspensionLimitRestitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public bool TakeLargeSlopeAsGround
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<Byte, Single> WheelsFrictionStiffnessModifiersBySurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, long disableSirenDelay, float environmentCollisionVerticalFrictionVerticalDotLimit, float environmentCollisionEdgesFrictionVerticalDotSoftLimit, float environmentCollisionEdgesFrictionVerticalDotHardLimit, float environmentCollisionEdgesFrictionHorizontalDotSoftLimit, float environmentCollisionEdgesFrictionHorizontalDotHardLimit, float environmentCollisionFlipFrictionVerticalDotLimit, IReadOnlyDictionary<Byte, Single> wheelsFrictionStiffnessModifiersBySurfaceType, float deathFromWaterOffsetY) { }

	[CompilerGenerated]
	public float get_DeathFromWaterOffsetY() { }

	[CompilerGenerated]
	public long get_DisableSirenDelay() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionEdgesFrictionHorizontalDotHardLimit() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionEdgesFrictionHorizontalDotSoftLimit() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionEdgesFrictionVerticalDotHardLimit() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionEdgesFrictionVerticalDotSoftLimit() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionFlipFrictionVerticalDotLimit() { }

	[CompilerGenerated]
	public float get_EnvironmentCollisionVerticalFrictionVerticalDotLimit() { }

	[CompilerGenerated]
	public float get_LargeSlopeGroundSurfaceAngleCos() { }

	[CompilerGenerated]
	public float get_LargeSlopeGroundSurfaceAngleInDegree() { }

	[CompilerGenerated]
	public float get_MaxAngleFromWheelsToGroundSurfaceCos() { }

	[CompilerGenerated]
	public float get_MaxAngleFromWheelsToGroundSurfaceInDegree() { }

	[CompilerGenerated]
	public float get_SuspensionLimitAllowedPenetration() { }

	[CompilerGenerated]
	public float get_SuspensionLimitErrorCorrection() { }

	[CompilerGenerated]
	public float get_SuspensionLimitRestitution() { }

	[CompilerGenerated]
	public bool get_TakeLargeSlopeAsGround() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<Byte, Single> get_WheelsFrictionStiffnessModifiersBySurfaceType() { }

}

