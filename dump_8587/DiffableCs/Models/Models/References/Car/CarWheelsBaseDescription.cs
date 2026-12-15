namespace Models.References.Car;

[BinarySerializable]
public class CarWheelsBaseDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <WheelBaseLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <WheelBaseWidth>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <WheelBaseOffsetZ>k__BackingField; //Field offset: 0x28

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

	public CarWheelsBaseDescription(string id, int index, float wheelBaseLength, float wheelBaseWidth, float wheelBaseOffsetZ) { }

	[CompilerGenerated]
	public float get_WheelBaseLength() { }

	[CompilerGenerated]
	public float get_WheelBaseOffsetZ() { }

	[CompilerGenerated]
	public float get_WheelBaseWidth() { }

}

