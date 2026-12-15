namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponCharacterSpeedDescriptions
{
	private static readonly Enum<WeaponCharacterSpeedDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly WeaponCharacterSpeedDescription <Default>k__BackingField; //Field offset: 0x8

	public static WeaponCharacterSpeedDescription Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<WeaponCharacterSpeedDescription> Enum
	{
		 get { } //Length: 78
	}

	private static WeaponCharacterSpeedDescriptions() { }

	[CompilerGenerated]
	public static WeaponCharacterSpeedDescription get_Default() { }

	public static ReadOnlyEnum<WeaponCharacterSpeedDescription> get_Enum() { }

	private static WeaponCharacterSpeedDescription New(string id, float sprintForwardSpeed, float sprintSideSpeed, float standForwardSpeed, float standSideSpeed, float standBackSpeed, float standAimedSpeed, float crouchSpeed, float crouchAimedSpeed, float surrenderedSpeed, float swimmingSpeed) { }

}

