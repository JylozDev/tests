namespace Game.Battle.Entities.Player.Camera;

public class BattleCameraModel
{
	private static readonly Quaternion _flip; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Quaternion <Orientation>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Quaternion <LookAtCameraOrientation>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Vector3 <Forward>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Vector3 <Right>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Vector3 <Up>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private float <DistanceToFollowTarget>k__BackingField; //Field offset: 0x60

	public float DistanceToFollowTarget
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Vector3 Forward
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private Quaternion LookAtCameraOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Vector3 Right
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3 Up
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private static BattleCameraModel() { }

	public BattleCameraModel() { }

	[CompilerGenerated]
	public float get_DistanceToFollowTarget() { }

	[CompilerGenerated]
	public Vector3 get_Forward() { }

	[CompilerGenerated]
	public Quaternion get_LookAtCameraOrientation() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_Right() { }

	[CompilerGenerated]
	public Vector3 get_Up() { }

	[CompilerGenerated]
	public void set_DistanceToFollowTarget(float value) { }

	[CompilerGenerated]
	public void set_Forward(Vector3 value) { }

	[CompilerGenerated]
	private void set_LookAtCameraOrientation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Orientation(Quaternion value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_Right(Vector3 value) { }

	[CompilerGenerated]
	public void set_Up(Vector3 value) { }

	public void SetPositionAndRotation(Vector3 position, Quaternion orientation) { }

}

