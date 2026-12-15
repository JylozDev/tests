namespace Models.References.Car;

[BinarySerializable]
public class CarHandlingDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <DriveAxleBias>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <BrakeAxleBias>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <HandBreakAcceleration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <ForwardMaxVelocity>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <BackwardMaxVelocity>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <AccelerationWindowMaxVelocity>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <ParkingVelocity>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <ParkingStopVelocity>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <ParkingMaxDuration>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <FlipMaxLinearVelocity>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <FlipMaxAngularVelocity>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <DriftingLateralLinearVelocityRatioOnBackAxis>k__BackingField; //Field offset: 0x4C

	public float AccelerationWindowMaxVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float BackwardMaxVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float BrakeAxleBias
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DriftingLateralLinearVelocityRatioOnBackAxis
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DriveAxleBias
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float FlipMaxAngularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float FlipMaxLinearVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ForwardMaxVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float HandBreakAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int ParkingMaxDuration
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float ParkingStopVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ParkingVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarHandlingDescription(string id, int index, float driveAxleBias, float brakeAxleBias, float handBreakAcceleration, float forwardMaxVelocity, float backwardMaxVelocity, float accelerationWindowMaxVelocity, float parkingVelocity, float parkingStopVelocity, int parkingMaxDuration, float flipMaxLinearVelocity, float flipMaxAngularVelocity, float driftingLateralLinearVelocityRatioOnBackAxis) { }

	[CompilerGenerated]
	public float get_AccelerationWindowMaxVelocity() { }

	[CompilerGenerated]
	public float get_BackwardMaxVelocity() { }

	[CompilerGenerated]
	public float get_BrakeAxleBias() { }

	[CompilerGenerated]
	public float get_DriftingLateralLinearVelocityRatioOnBackAxis() { }

	[CompilerGenerated]
	public float get_DriveAxleBias() { }

	[CompilerGenerated]
	public float get_FlipMaxAngularVelocity() { }

	[CompilerGenerated]
	public float get_FlipMaxLinearVelocity() { }

	[CompilerGenerated]
	public float get_ForwardMaxVelocity() { }

	[CompilerGenerated]
	public float get_HandBreakAcceleration() { }

	[CompilerGenerated]
	public int get_ParkingMaxDuration() { }

	[CompilerGenerated]
	public float get_ParkingStopVelocity() { }

	[CompilerGenerated]
	public float get_ParkingVelocity() { }

}

