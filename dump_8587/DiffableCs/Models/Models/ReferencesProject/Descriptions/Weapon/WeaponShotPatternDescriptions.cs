namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponShotPatternDescriptions
{
	private static readonly Enum<WeaponShotPatternDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly WeaponShotPatternDescription <SingleShot>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly WeaponShotPatternDescription <HipShotgunShot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly WeaponShotPatternDescription <AimedShotgunShot>k__BackingField; //Field offset: 0x18

	public static WeaponShotPatternDescription AimedShotgunShot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<WeaponShotPatternDescription> Enum
	{
		 get { } //Length: 78
	}

	public static WeaponShotPatternDescription HipShotgunShot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static WeaponShotPatternDescription SingleShot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static WeaponShotPatternDescriptions() { }

	[CompilerGenerated]
	public static WeaponShotPatternDescription get_AimedShotgunShot() { }

	public static ReadOnlyEnum<WeaponShotPatternDescription> get_Enum() { }

	[CompilerGenerated]
	public static WeaponShotPatternDescription get_HipShotgunShot() { }

	[CompilerGenerated]
	public static WeaponShotPatternDescription get_SingleShot() { }

	private static WeaponShotPatternDescription New(string id, WeaponShotPattern[] patterns) { }

}

