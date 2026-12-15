namespace Models.Models.BattleCharacterDamageZone;

public class BattleCharacterDamageZoneModel
{
	private readonly IPrimitiveData<DamageZoneEffectDescription> _effect; //Field offset: 0x10
	[CompilerGenerated]
	private DamageZoneEffectDescription <LastEffect>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <DamageCooldownEndTs>k__BackingField; //Field offset: 0x20

	public long DamageCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public DamageZoneEffectDescription Effect
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public DamageZoneEffectDescription LastEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BattleCharacterDamageZoneModel(IPrimitiveData<DamageZoneEffectDescription> effect) { }

	[CompilerGenerated]
	public long get_DamageCooldownEndTs() { }

	public DamageZoneEffectDescription get_Effect() { }

	[CompilerGenerated]
	public DamageZoneEffectDescription get_LastEffect() { }

	[CompilerGenerated]
	public void set_DamageCooldownEndTs(long value) { }

	public void set_Effect(DamageZoneEffectDescription value) { }

	[CompilerGenerated]
	public void set_LastEffect(DamageZoneEffectDescription value) { }

}

