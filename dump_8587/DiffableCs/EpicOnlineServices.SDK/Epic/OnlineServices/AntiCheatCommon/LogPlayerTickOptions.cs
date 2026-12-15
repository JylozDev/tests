namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerTickOptions
{
	[CompilerGenerated]
	private IntPtr <PlayerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<Vec3f> <PlayerPosition>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<Quat> <PlayerViewRotation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsPlayerViewZoomed>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private float <PlayerHealth>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private AntiCheatCommonPlayerMovementState <PlayerMovementState>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private Nullable<Vec3f> <PlayerViewPosition>k__BackingField; //Field offset: 0x38

	public bool IsPlayerViewZoomed
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPtr PlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float PlayerHealth
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public AntiCheatCommonPlayerMovementState PlayerMovementState
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<Vec3f> PlayerPosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Vec3f> PlayerViewPosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Quat> PlayerViewRotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsPlayerViewZoomed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_PlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_PlayerHealth() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonPlayerMovementState get_PlayerMovementState() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_PlayerPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_PlayerViewPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Quat> get_PlayerViewRotation() { }

	[CompilerGenerated]
	public void set_IsPlayerViewZoomed(bool value) { }

	[CompilerGenerated]
	public void set_PlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_PlayerHealth(float value) { }

	[CompilerGenerated]
	public void set_PlayerMovementState(AntiCheatCommonPlayerMovementState value) { }

	[CompilerGenerated]
	public void set_PlayerPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_PlayerViewPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_PlayerViewRotation(Nullable<Quat> value) { }

}

