namespace Models.Models.GrenadeTransform;

public class GrenadeTransformModel : IPositionModel
{
	private readonly IPrimitiveData<Vector3> _sourcePosition; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x18

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3 SourcePosition
	{
		 get { } //Length: 207
		 set { } //Length: 29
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

	public GrenadeTransformModel(IPrimitiveData<Vector3> sourcePosition) { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public Vector3 get_SourcePosition() { }

	public override float get_X() { }

	public override float get_Y() { }

	public override float get_Z() { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	public void set_SourcePosition(Vector3 value) { }

}

