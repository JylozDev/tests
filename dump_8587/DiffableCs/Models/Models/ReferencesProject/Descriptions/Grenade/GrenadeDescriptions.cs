namespace Models.ReferencesProject.Descriptions.Grenade;

public static class GrenadeDescriptions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public DamageTypeDescription periodDamageTypeSpecialEffect; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal DamageTypeDescription <New>b__0() { }

	}

	private static readonly Enum<GrenadeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly GrenadeDescription <FragGrenade>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly GrenadeDescription <FlashGrenade>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly GrenadeDescription <SmokeGrenade>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly GrenadeDescription <GasGrenade>k__BackingField; //Field offset: 0x20

	public static ReadOnlyEnum<GrenadeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static GrenadeDescription FlashGrenade
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static GrenadeDescription FragGrenade
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static GrenadeDescription GasGrenade
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static GrenadeDescription SmokeGrenade
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static GrenadeDescriptions() { }

	public static ReadOnlyEnum<GrenadeDescription> get_Enum() { }

	[CompilerGenerated]
	public static GrenadeDescription get_FlashGrenade() { }

	[CompilerGenerated]
	public static GrenadeDescription get_FragGrenade() { }

	[CompilerGenerated]
	public static GrenadeDescription get_GasGrenade() { }

	[CompilerGenerated]
	public static GrenadeDescription get_SmokeGrenade() { }

	private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage) { }

	private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, bool instantBlindSpecialEffect) { }

	private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect) { }

	private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage, float specialEffectsRadius, int periodsCount, int periodDuration, int periodDamageSpecialEffect, DamageTypeDescription periodDamageTypeSpecialEffect, bool instantBlindSpecialEffect = false, bool isPeriodSmokeSpecialEffect = false) { }

}

