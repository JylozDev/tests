namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <ShotCooldown>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IWeaponDamage <Damage>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <Range>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <SquaredRange>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <HeadDamageModifier>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <Magazine>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly long <ReloadPrecastTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <ReloadCastTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<WeaponReloadTypeDescription> <ReloadTypeFunc>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly long <MinReloadCastTime>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly long <AimingInTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly long <AimingOutTime>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Func<WeaponSpreadDescription> <SpreadFunc>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Func<WeaponShotPatternDescription> <HipShotPatternFunc>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly Func<WeaponShotPatternDescription> <AimedShotPatternFunc>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly long <TakeInTime>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Func<WeaponCharacterSpeedDescription> <CharacterSpeedFunc>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Func<AmmoDescription> <AmmoFunc>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly Func<BattleCharacterAnimatorMaskDescription> <MeleeAttackCharacterAnimatorMaskMaleFunc>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly Func<BattleCharacterAnimatorMaskDescription> <MeleeAttackCharacterAnimatorMaskFemaleFunc>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly Func<WeaponAimModeDescription> <ThirdPersonAimModeFunc>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly Func<WeaponAimModeDescription> <FirstPersonAimModeFunc>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly bool <IsAutomatic>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly bool <IsPistolPose>k__BackingField; //Field offset: 0xC1

	public WeaponShotPatternDescription AimedShotPattern
	{
		 get { } //Length: 40
	}

	public Func<WeaponShotPatternDescription> AimedShotPatternFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long AimingInTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long AimingOutTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AmmoDescription Ammo
	{
		 get { } //Length: 40
	}

	public Func<AmmoDescription> AmmoFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool CanChangeAimMode
	{
		 get { } //Length: 52
	}

	public CharacterSpeed CharacterSpeed
	{
		 get { } //Length: 49
	}

	public Func<WeaponCharacterSpeedDescription> CharacterSpeedFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IWeaponDamage Damage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponAimModeDescription FirstPersonAimMode
	{
		 get { } //Length: 40
	}

	public Func<WeaponAimModeDescription> FirstPersonAimModeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool HasReloadPrecast
	{
		 get { } //Length: 9
	}

	public float HeadDamageModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WeaponShotPatternDescription HipShotPattern
	{
		 get { } //Length: 37
	}

	public Func<WeaponShotPatternDescription> HipShotPatternFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAutomatic
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsPistolPose
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Magazine
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskFemale
	{
		 get { } //Length: 40
	}

	public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskFemaleFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterAnimatorMaskDescription MeleeAttackCharacterAnimatorMaskMale
	{
		 get { } //Length: 40
	}

	public Func<BattleCharacterAnimatorMaskDescription> MeleeAttackCharacterAnimatorMaskMaleFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long MinReloadCastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Range
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long ReloadCastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ReloadPrecastTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ReloadRoundsCount
	{
		 get { } //Length: 68
	}

	public WeaponReloadTypeDescription ReloadType
	{
		 get { } //Length: 37
	}

	public Func<WeaponReloadTypeDescription> ReloadTypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ShotCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponSpread Spread
	{
		 get { } //Length: 46
	}

	public Func<WeaponSpreadDescription> SpreadFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SquaredRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long TakeInTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponAimModeDescription ThirdPersonAimMode
	{
		 get { } //Length: 40
	}

	public Func<WeaponAimModeDescription> ThirdPersonAimModeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponDescription(string id, int index, long shotCooldown, IWeaponDamage damage, float headDamageModifier, int magazine, long reloadPrecastTime, long reloadCastTime, long minReloadCastTime, long aimingInTime, long aimingOutTime, Func<WeaponSpreadDescription> spreadFunc, long takeInTime, Func<WeaponCharacterSpeedDescription> characterSpeedFunc, Func<WeaponShotPatternDescription> hipShotPatternFunc, Func<WeaponShotPatternDescription> aimedShotPatternFunc, Func<AmmoDescription> ammoFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskMaleFunc, Func<BattleCharacterAnimatorMaskDescription> meleeAttackCharacterAnimatorMaskFemaleFunc, Func<WeaponAimModeDescription> thirdPersonAimModeFunc, Func<WeaponAimModeDescription> firstPersonAimModeFunc, bool isAutomatic, bool isPistolPose, Func<WeaponReloadTypeDescription> reloadTypeFunc) { }

	public WeaponShotPatternDescription get_AimedShotPattern() { }

	[CompilerGenerated]
	public Func<WeaponShotPatternDescription> get_AimedShotPatternFunc() { }

	[CompilerGenerated]
	public long get_AimingInTime() { }

	[CompilerGenerated]
	public long get_AimingOutTime() { }

	public AmmoDescription get_Ammo() { }

	[CompilerGenerated]
	public Func<AmmoDescription> get_AmmoFunc() { }

	public bool get_CanChangeAimMode() { }

	public CharacterSpeed get_CharacterSpeed() { }

	[CompilerGenerated]
	public Func<WeaponCharacterSpeedDescription> get_CharacterSpeedFunc() { }

	[CompilerGenerated]
	public IWeaponDamage get_Damage() { }

	public WeaponAimModeDescription get_FirstPersonAimMode() { }

	[CompilerGenerated]
	public Func<WeaponAimModeDescription> get_FirstPersonAimModeFunc() { }

	public bool get_HasReloadPrecast() { }

	[CompilerGenerated]
	public float get_HeadDamageModifier() { }

	public WeaponShotPatternDescription get_HipShotPattern() { }

	[CompilerGenerated]
	public Func<WeaponShotPatternDescription> get_HipShotPatternFunc() { }

	[CompilerGenerated]
	public bool get_IsAutomatic() { }

	[CompilerGenerated]
	public bool get_IsPistolPose() { }

	[CompilerGenerated]
	public int get_Magazine() { }

	public BattleCharacterAnimatorMaskDescription get_MeleeAttackCharacterAnimatorMaskFemale() { }

	[CompilerGenerated]
	public Func<BattleCharacterAnimatorMaskDescription> get_MeleeAttackCharacterAnimatorMaskFemaleFunc() { }

	public BattleCharacterAnimatorMaskDescription get_MeleeAttackCharacterAnimatorMaskMale() { }

	[CompilerGenerated]
	public Func<BattleCharacterAnimatorMaskDescription> get_MeleeAttackCharacterAnimatorMaskMaleFunc() { }

	[CompilerGenerated]
	public long get_MinReloadCastTime() { }

	[CompilerGenerated]
	public float get_Range() { }

	[CompilerGenerated]
	public long get_ReloadCastTime() { }

	[CompilerGenerated]
	public long get_ReloadPrecastTime() { }

	public int get_ReloadRoundsCount() { }

	public WeaponReloadTypeDescription get_ReloadType() { }

	[CompilerGenerated]
	public Func<WeaponReloadTypeDescription> get_ReloadTypeFunc() { }

	[CompilerGenerated]
	public long get_ShotCooldown() { }

	public WeaponSpread get_Spread() { }

	[CompilerGenerated]
	public Func<WeaponSpreadDescription> get_SpreadFunc() { }

	[CompilerGenerated]
	public float get_SquaredRange() { }

	[CompilerGenerated]
	public long get_TakeInTime() { }

	public WeaponAimModeDescription get_ThirdPersonAimMode() { }

	[CompilerGenerated]
	public Func<WeaponAimModeDescription> get_ThirdPersonAimModeFunc() { }

}

