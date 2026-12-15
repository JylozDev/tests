namespace Models.References.Melee;

[BinarySerializable]
public class MeleeAttackConfig
{
	[CompilerGenerated]
	private readonly long <AttackTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <CooldownTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Damage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DamageHead>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <Range>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <SqrRange>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly float <CastHeightStand>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <CastHeightCrouch>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly float <CastLength>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <CastRadius>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly float <MaxTargetYawCos>k__BackingField; //Field offset: 0x40

	public long AttackTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float CastHeightCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CastHeightStand
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CastLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float CastRadius
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Damage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int DamageHead
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float MaxTargetYawCos
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Range
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float SqrRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public MeleeAttackConfig(long attackTime, long cooldownTime, int damage, int damageHead, float castHeightStand, float castHeightCrouch, float castLength, float castRadius, float maxTargetYawCos) { }

	[CompilerGenerated]
	public long get_AttackTime() { }

	[CompilerGenerated]
	public float get_CastHeightCrouch() { }

	[CompilerGenerated]
	public float get_CastHeightStand() { }

	[CompilerGenerated]
	public float get_CastLength() { }

	[CompilerGenerated]
	public float get_CastRadius() { }

	[CompilerGenerated]
	public long get_CooldownTime() { }

	[CompilerGenerated]
	public int get_Damage() { }

	[CompilerGenerated]
	public int get_DamageHead() { }

	[CompilerGenerated]
	public float get_MaxTargetYawCos() { }

	[CompilerGenerated]
	public float get_Range() { }

	[CompilerGenerated]
	public float get_SqrRange() { }

}

