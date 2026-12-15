namespace Models.References.Cargo;

[BinarySerializable]
public class CargoConfig
{
	[CompilerGenerated]
	private readonly int <RotationSectorCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <DropOffset>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <Gravity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <AirResistance>k__BackingField; //Field offset: 0x24

	public float AirResistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Vector3 DropOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float Gravity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int RotationSectorCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public CargoConfig(int rotationSectorCount, Vector3 dropOffset, float gravity, float airResistance) { }

	[CompilerGenerated]
	public float get_AirResistance() { }

	[CompilerGenerated]
	public Vector3 get_DropOffset() { }

	[CompilerGenerated]
	public float get_Gravity() { }

	[CompilerGenerated]
	public int get_RotationSectorCount() { }

}

