namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogPlayerTakeDamageOptions
{
	[CompilerGenerated]
	private IntPtr <VictimPlayerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<Vec3f> <VictimPlayerPosition>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<Quat> <VictimPlayerViewRotation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IntPtr <AttackerPlayerHandle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<Vec3f> <AttackerPlayerPosition>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Quat> <AttackerPlayerViewRotation>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsHitscanAttack>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private bool <HasLineOfSight>k__BackingField; //Field offset: 0x5D
	[CompilerGenerated]
	private bool <IsCriticalHit>k__BackingField; //Field offset: 0x5E
	[CompilerGenerated]
	private uint <HitBoneId_DEPRECATED>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <DamageTaken>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private float <HealthRemaining>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private AntiCheatCommonPlayerTakeDamageSource <DamageSource>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private AntiCheatCommonPlayerTakeDamageType <DamageType>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private AntiCheatCommonPlayerTakeDamageResult <DamageResult>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private Nullable<LogPlayerUseWeaponData> <PlayerUseWeaponData>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private uint <TimeSincePlayerUseWeaponMs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Nullable<Vec3f> <DamagePosition>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private Nullable<Vec3f> <AttackerPlayerViewPosition>k__BackingField; //Field offset: 0xCC

	public IntPtr AttackerPlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<Vec3f> AttackerPlayerPosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Vec3f> AttackerPlayerViewPosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Nullable<Quat> AttackerPlayerViewRotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	public Nullable<Vec3f> DamagePosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public AntiCheatCommonPlayerTakeDamageResult DamageResult
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonPlayerTakeDamageSource DamageSource
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float DamageTaken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public AntiCheatCommonPlayerTakeDamageType DamageType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasLineOfSight
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float HealthRemaining
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public uint HitBoneId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsCriticalHit
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsHitscanAttack
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<LogPlayerUseWeaponData> PlayerUseWeaponData
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 44
		[CompilerGenerated]
		 set { } //Length: 54
	}

	public uint TimeSincePlayerUseWeaponMs
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public IntPtr VictimPlayerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<Vec3f> VictimPlayerPosition
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Quat> VictimPlayerViewRotation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 17
		[CompilerGenerated]
		 set { } //Length: 14
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_AttackerPlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_AttackerPlayerPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_AttackerPlayerViewPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Quat> get_AttackerPlayerViewRotation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_DamagePosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonPlayerTakeDamageResult get_DamageResult() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonPlayerTakeDamageSource get_DamageSource() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_DamageTaken() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonPlayerTakeDamageType get_DamageType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_HasLineOfSight() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_HealthRemaining() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_HitBoneId_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsCriticalHit() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsHitscanAttack() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<LogPlayerUseWeaponData> get_PlayerUseWeaponData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_TimeSincePlayerUseWeaponMs() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_VictimPlayerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Vec3f> get_VictimPlayerPosition() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<Quat> get_VictimPlayerViewRotation() { }

	[CompilerGenerated]
	public void set_AttackerPlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_AttackerPlayerPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_AttackerPlayerViewPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_AttackerPlayerViewRotation(Nullable<Quat> value) { }

	[CompilerGenerated]
	public void set_DamagePosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_DamageResult(AntiCheatCommonPlayerTakeDamageResult value) { }

	[CompilerGenerated]
	public void set_DamageSource(AntiCheatCommonPlayerTakeDamageSource value) { }

	[CompilerGenerated]
	public void set_DamageTaken(float value) { }

	[CompilerGenerated]
	public void set_DamageType(AntiCheatCommonPlayerTakeDamageType value) { }

	[CompilerGenerated]
	public void set_HasLineOfSight(bool value) { }

	[CompilerGenerated]
	public void set_HealthRemaining(float value) { }

	[CompilerGenerated]
	public void set_HitBoneId_DEPRECATED(uint value) { }

	[CompilerGenerated]
	public void set_IsCriticalHit(bool value) { }

	[CompilerGenerated]
	public void set_IsHitscanAttack(bool value) { }

	[CompilerGenerated]
	public void set_PlayerUseWeaponData(Nullable<LogPlayerUseWeaponData> value) { }

	[CompilerGenerated]
	public void set_TimeSincePlayerUseWeaponMs(uint value) { }

	[CompilerGenerated]
	public void set_VictimPlayerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_VictimPlayerPosition(Nullable<Vec3f> value) { }

	[CompilerGenerated]
	public void set_VictimPlayerViewRotation(Nullable<Quat> value) { }

}

