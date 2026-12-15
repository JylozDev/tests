namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponReloadTypeDescriptions
{
	private static readonly Enum<WeaponReloadTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly WeaponReloadTypeDescription <ShotgunType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly WeaponReloadTypeDescription <MagazineType>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<WeaponReloadTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static WeaponReloadTypeDescription MagazineType
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static WeaponReloadTypeDescription ShotgunType
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static WeaponReloadTypeDescriptions() { }

	public static ReadOnlyEnum<WeaponReloadTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static WeaponReloadTypeDescription get_MagazineType() { }

	[CompilerGenerated]
	public static WeaponReloadTypeDescription get_ShotgunType() { }

	private static WeaponReloadTypeDescription New(string id, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot) { }

}

