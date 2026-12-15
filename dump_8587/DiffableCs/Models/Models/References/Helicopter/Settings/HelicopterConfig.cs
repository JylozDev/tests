namespace Models.References.Helicopter.Settings;

[BinarySerializable]
public class HelicopterConfig
{
	[CompilerGenerated]
	private readonly float <SuspensionLimitAllowedPenetration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <SuspensionLimitErrorCorrection>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <SuspensionLimitRestitution>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MinTouchGroundWheelsForGroundedHandlingState>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <MaxAngleFromWheelsToGroundSurfaceInDegree>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <LargeSlopeGroundSurfaceAngleInDegree>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <MaxAngleFromWheelsToGroundSurfaceCos>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <LargeSlopeGroundSurfaceAngleCos>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <TakeLargeSlopeAsGround>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <DeathFromWaterOffsetY>k__BackingField; //Field offset: 0x34

	public float DeathFromWaterOffsetY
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

	public int MinTouchGroundWheelsForGroundedHandlingState
	{
		[CompilerGenerated]
		 get { } //Length: 4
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

	public HelicopterConfig(float suspensionLimitAllowedPenetration, float suspensionLimitErrorCorrection, float suspensionLimitRestitution, int minTouchGroundWheelsForGroundedHandlingState, float maxAngleFromWheelsToGroundSurfaceInDegree, float largeSlopeGroundSurfaceAngleInDegree, bool takeLargeSlopeAsGround, float deathFromWaterOffsetY) { }

	[CompilerGenerated]
	public float get_DeathFromWaterOffsetY() { }

	[CompilerGenerated]
	public float get_LargeSlopeGroundSurfaceAngleCos() { }

	[CompilerGenerated]
	public float get_LargeSlopeGroundSurfaceAngleInDegree() { }

	[CompilerGenerated]
	public float get_MaxAngleFromWheelsToGroundSurfaceCos() { }

	[CompilerGenerated]
	public float get_MaxAngleFromWheelsToGroundSurfaceInDegree() { }

	[CompilerGenerated]
	public int get_MinTouchGroundWheelsForGroundedHandlingState() { }

	[CompilerGenerated]
	public float get_SuspensionLimitAllowedPenetration() { }

	[CompilerGenerated]
	public float get_SuspensionLimitErrorCorrection() { }

	[CompilerGenerated]
	public float get_SuspensionLimitRestitution() { }

	[CompilerGenerated]
	public bool get_TakeLargeSlopeAsGround() { }

}

