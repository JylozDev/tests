namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectMovementDescription
{
	[CompilerGenerated]
	private readonly Vector3 <Position1>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Quaternion <Orientation1>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly Vector3 <Position2>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly Quaternion <Orientation2>k__BackingField; //Field offset: 0x38

	public Quaternion Orientation1
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Quaternion Orientation2
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public Vector3 Position1
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position2
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public KinematicObjectMovementDescription(in Vector3 position1, in Quaternion orientation1, in Vector3 position2, in Quaternion orientation2) { }

	[CompilerGenerated]
	public Quaternion get_Orientation1() { }

	[CompilerGenerated]
	public Quaternion get_Orientation2() { }

	[CompilerGenerated]
	public Vector3 get_Position1() { }

	[CompilerGenerated]
	public Vector3 get_Position2() { }

}

