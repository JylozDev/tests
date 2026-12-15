namespace Game.Battle.EntityModel.Player.Debug;

public class ShotBlockedDebugModel
{
	[CompilerGenerated]
	private bool <IsCalculated>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <ShotPosition>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private Vector3 <CameraHitPosition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HasCameraHit>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private PhysicsBodyId <CameraHitBodyId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <HasShotHit>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Vector3 <ShotHitPosition>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private PhysicsBodyId <ShotHitBodyId>k__BackingField; //Field offset: 0x48

	public private PhysicsBodyId CameraHitBodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector3 CameraHitPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private bool HasCameraHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HasShotHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsCalculated
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private PhysicsBodyId ShotHitBodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector3 ShotHitPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 ShotPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public ShotBlockedDebugModel() { }

	[CompilerGenerated]
	public PhysicsBodyId get_CameraHitBodyId() { }

	[CompilerGenerated]
	public Vector3 get_CameraHitPosition() { }

	[CompilerGenerated]
	public bool get_HasCameraHit() { }

	[CompilerGenerated]
	public bool get_HasShotHit() { }

	[CompilerGenerated]
	public bool get_IsCalculated() { }

	[CompilerGenerated]
	public PhysicsBodyId get_ShotHitBodyId() { }

	[CompilerGenerated]
	public Vector3 get_ShotHitPosition() { }

	[CompilerGenerated]
	public Vector3 get_ShotPosition() { }

	[Conditional("DEVELOP")]
	public void Reset() { }

	[CompilerGenerated]
	private void set_CameraHitBodyId(PhysicsBodyId value) { }

	[CompilerGenerated]
	private void set_CameraHitPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_HasCameraHit(bool value) { }

	[CompilerGenerated]
	private void set_HasShotHit(bool value) { }

	[CompilerGenerated]
	private void set_IsCalculated(bool value) { }

	[CompilerGenerated]
	private void set_ShotHitBodyId(PhysicsBodyId value) { }

	[CompilerGenerated]
	private void set_ShotHitPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_ShotPosition(Vector3 value) { }

	[Conditional("DEVELOP")]
	public void SetAim(Vector3 shotPosition, Vector3 cameraHitPosition, RaycastResult cameraRaycastResult) { }

	[Conditional("DEVELOP")]
	public void SetShotHit(Vector3 shotHitPosition, PhysicsBodyId shotHitBodyId) { }

}

