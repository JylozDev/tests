namespace Models.Models.KinematicObjectTransform;

public class KinematicObjectTransformModel : IPositionModel
{
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Quaternion <Orientation>k__BackingField; //Field offset: 0x1C

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override float X
	{
		 get { } //Length: 14
	}

	public override float Y
	{
		 get { } //Length: 14
	}

	public override float Z
	{
		 get { } //Length: 14
	}

	public KinematicObjectTransformModel() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

	[CompilerGenerated]
	public void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

