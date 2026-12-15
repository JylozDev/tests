namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly IReadOnlyList<CarTransmissionGearDescription> <ForwardGears>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <DriveForceAcceleration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <ReverseDriveForceAcceleration>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <BrakeForceAcceleration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <GearShiftDuration>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <GearShiftCooldown>k__BackingField; //Field offset: 0x40

	public float BrakeForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DriveForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long GearShiftCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long GearShiftDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float ReverseDriveForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarTransmissionDescription(string id, int index, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown, IReadOnlyList<CarTransmissionGearDescription> forwardGears) { }

	[CompilerGenerated]
	public float get_BrakeForceAcceleration() { }

	[CompilerGenerated]
	public float get_DriveForceAcceleration() { }

	[CompilerGenerated]
	public IReadOnlyList<CarTransmissionGearDescription> get_ForwardGears() { }

	[CompilerGenerated]
	public long get_GearShiftCooldown() { }

	[CompilerGenerated]
	public long get_GearShiftDuration() { }

	[CompilerGenerated]
	public float get_ReverseDriveForceAcceleration() { }

}

