namespace Models.Models.CharacterControllerGround;

public class CharacterControllerGroundModel
{
	private readonly IPrimitiveData<Byte> _groundSurfaceType; //Field offset: 0x10
	[CompilerGenerated]
	private bool <GroundFound>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector3 <GroundPoint>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Vector3 <GroundNormal>k__BackingField; //Field offset: 0x28

	public private bool GroundFound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Vector3 GroundNormal
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 GroundPoint
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public byte GroundSurfaceType
	{
		 get { } //Length: 70
	}

	public CharacterControllerGroundModel(IPrimitiveData<Byte> groundSurfaceType) { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_GroundFound() { }

	[CompilerGenerated]
	public Vector3 get_GroundNormal() { }

	[CompilerGenerated]
	public Vector3 get_GroundPoint() { }

	public byte get_GroundSurfaceType() { }

	[CompilerGenerated]
	private void set_GroundFound(bool value) { }

	[CompilerGenerated]
	private void set_GroundNormal(Vector3 value) { }

	[CompilerGenerated]
	private void set_GroundPoint(Vector3 value) { }

	public void Update(bool groundFound, Vector3 groundPoint, Vector3 groundNormal, byte groundSurfaceType) { }

}

