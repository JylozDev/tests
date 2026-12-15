namespace Models.ReferencesProject.Descriptions.DamageZone;

public static class DamageZoneEffectDescriptions
{
	private static readonly Enum<DamageZoneEffectDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly DamageZoneEffectDescription <Default>k__BackingField; //Field offset: 0x8

	public static DamageZoneEffectDescription Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<DamageZoneEffectDescription> Enum
	{
		 get { } //Length: 78
	}

	private static DamageZoneEffectDescriptions() { }

	[CompilerGenerated]
	public static DamageZoneEffectDescription get_Default() { }

	public static ReadOnlyEnum<DamageZoneEffectDescription> get_Enum() { }

	private static DamageZoneEffectDescription New(string id, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump) { }

}

