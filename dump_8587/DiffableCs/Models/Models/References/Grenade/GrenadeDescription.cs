namespace Models.References.Grenade;

[BinarySerializable]
public class GrenadeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <TriggerTimer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <PeriodsCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <PeriodDuration>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly IGrenadeInstantDamage <InstantDamage>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <SpecialEffectsRadius>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <InstantBlindSpecialEffect>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly bool <IsPeriodSmokeSpecialEffect>k__BackingField; //Field offset: 0x3D
	[CompilerGenerated]
	private readonly int <PeriodDamageSpecialEffect>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<DamageTypeDescription> <PeriodDamageTypeSpecialEffectFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsMustSleepOnTrigger>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <IsPeriodDamageSpecialEffect>k__BackingField; //Field offset: 0x51

	public bool InstantBlindSpecialEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IGrenadeInstantDamage InstantDamage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMustSleepOnTrigger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPeriodDamageSpecialEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPeriodSmokeSpecialEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PeriodDamageSpecialEffect
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DamageTypeDescription PeriodDamageTypeSpecialEffect
	{
		 get { } //Length: 37
	}

	public Func<DamageTypeDescription> PeriodDamageTypeSpecialEffectFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PeriodDuration
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int PeriodsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float SpecialEffectsRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long TriggerTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadeDescription(string id, int index, long triggerTimer, IGrenadeInstantDamage instantDamage, float specialEffectsRadius, bool instantBlindSpecialEffect, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect, int periodDamageSpecialEffect, Func<DamageTypeDescription> periodDamageTypeSpecialEffectFunc) { }

	[CompilerGenerated]
	public bool get_InstantBlindSpecialEffect() { }

	[CompilerGenerated]
	public IGrenadeInstantDamage get_InstantDamage() { }

	[CompilerGenerated]
	public bool get_IsMustSleepOnTrigger() { }

	[CompilerGenerated]
	public bool get_IsPeriodDamageSpecialEffect() { }

	[CompilerGenerated]
	public bool get_IsPeriodSmokeSpecialEffect() { }

	[CompilerGenerated]
	public int get_PeriodDamageSpecialEffect() { }

	public DamageTypeDescription get_PeriodDamageTypeSpecialEffect() { }

	[CompilerGenerated]
	public Func<DamageTypeDescription> get_PeriodDamageTypeSpecialEffectFunc() { }

	[CompilerGenerated]
	public int get_PeriodDuration() { }

	[CompilerGenerated]
	public int get_PeriodsCount() { }

	[CompilerGenerated]
	public float get_SpecialEffectsRadius() { }

	[CompilerGenerated]
	public long get_TriggerTimer() { }

}

