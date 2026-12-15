namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionGearDescription
{
	[CompilerGenerated]
	private readonly float <ShiftDownVelocityNormalized>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <ShiftUpVelocityNormalized>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <AccelerationNormalized>k__BackingField; //Field offset: 0x18

	public float AccelerationNormalized
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ShiftDownVelocityNormalized
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float ShiftUpVelocityNormalized
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarTransmissionGearDescription(float accelerationNormalized, float shiftDownVelocityNormalized, float shiftUpVelocityNormalized) { }

	[CompilerGenerated]
	public float get_AccelerationNormalized() { }

	[CompilerGenerated]
	public float get_ShiftDownVelocityNormalized() { }

	[CompilerGenerated]
	public float get_ShiftUpVelocityNormalized() { }

}

