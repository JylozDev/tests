namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerUseWeaponData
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
	private bool <IsMeleeAttack>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private Utf8String <WeaponName>k__BackingField; //Field offset: 0x30

	public bool IsMeleeAttack
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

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

	public Nullable<Vec3f> PlayerPosition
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

	public Utf8String WeaponName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsMeleeAttack() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsPlayerViewZoomed() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_PlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_PlayerPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Quat> get_PlayerViewRotation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_WeaponName() { }

	[CompilerGenerated]
	public void set_IsMeleeAttack(bool value) { }

	[CompilerGenerated]
	public void set_IsPlayerViewZoomed(bool value) { }

	[CompilerGenerated]
	public void set_PlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_PlayerPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_PlayerViewRotation(Nullable<Quat> value) { }

	[CompilerGenerated]
	public void set_WeaponName(Utf8String value) { }

}

