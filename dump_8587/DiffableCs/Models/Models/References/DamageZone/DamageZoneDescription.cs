namespace Models.References.DamageZone;

[BinarySerializable]
public class DamageZoneDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public DamageZoneEffectDescription effect; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal DamageZoneEffectDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly CollidersDescription <Colliders>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<DamageZoneEffectDescription> <EffectFunc>k__BackingField; //Field offset: 0x18

	public CollidersDescription Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageZoneEffectDescription Effect
	{
		 get { } //Length: 37
	}

	public Func<DamageZoneEffectDescription> EffectFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageZoneDescription(CollidersDescription colliders, Func<DamageZoneEffectDescription> effectFunc) { }

	[CompilerGenerated]
	public CollidersDescription get_Colliders() { }

	public DamageZoneEffectDescription get_Effect() { }

	[CompilerGenerated]
	public Func<DamageZoneEffectDescription> get_EffectFunc() { }

	public static DamageZoneDescription New(CollidersDescription colliders, DamageZoneEffectDescription effect) { }

}

