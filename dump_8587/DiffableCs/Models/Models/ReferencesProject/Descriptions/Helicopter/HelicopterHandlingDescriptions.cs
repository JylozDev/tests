namespace Models.ReferencesProject.Descriptions.Helicopter;

public static class HelicopterHandlingDescriptions
{
	private static readonly Enum<HelicopterHandlingDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly HelicopterHandlingDescription <RomanovR22_1>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly HelicopterHandlingDescription <RomanovR8_1>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<HelicopterHandlingDescription> Enum
	{
		 get { } //Length: 78
	}

	public static HelicopterHandlingDescription RomanovR22_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static HelicopterHandlingDescription RomanovR8_1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static HelicopterHandlingDescriptions() { }

	public static ReadOnlyEnum<HelicopterHandlingDescription> get_Enum() { }

	[CompilerGenerated]
	public static HelicopterHandlingDescription get_RomanovR22_1() { }

	[CompilerGenerated]
	public static HelicopterHandlingDescription get_RomanovR8_1() { }

	private static HelicopterHandlingDescription New(string id, float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float linearVelocityDamping, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float maxTiltAngleDegree, float sideSlipForceModifier, float sideSlipTorqueModifier, float maxHeightSoft, float maxHeightHard, float tiltAdditionalForceModifier) { }

}

