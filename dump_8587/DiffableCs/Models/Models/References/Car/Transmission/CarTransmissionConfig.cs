namespace Models.References.Car.Transmission;

[BinarySerializable]
public class CarTransmissionConfig
{
	[CompilerGenerated]
	private readonly int <MaxForwardGearsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxGearsCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <ReverseGear>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <FirstGear>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly float <ReverseGearStartVelocity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <AirResistanceMinAcceleration>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <AirResistanceMaxAcceleration>k__BackingField; //Field offset: 0x28

	public float AirResistanceMaxAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float AirResistanceMinAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int FirstGear
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxForwardGearsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxGearsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ReverseGear
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float ReverseGearStartVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CarTransmissionConfig(int maxForwardGearsCount, int reverseGear, int firstGear, float reverseGearStartVelocity, float airResistanceMinAcceleration, float airResistanceMaxAcceleration) { }

	[CompilerGenerated]
	public float get_AirResistanceMaxAcceleration() { }

	[CompilerGenerated]
	public float get_AirResistanceMinAcceleration() { }

	[CompilerGenerated]
	public int get_FirstGear() { }

	[CompilerGenerated]
	public int get_MaxForwardGearsCount() { }

	[CompilerGenerated]
	public int get_MaxGearsCount() { }

	[CompilerGenerated]
	public int get_ReverseGear() { }

	[CompilerGenerated]
	public float get_ReverseGearStartVelocity() { }

}

