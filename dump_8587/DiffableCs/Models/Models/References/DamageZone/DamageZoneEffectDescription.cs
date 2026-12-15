namespace Models.References.DamageZone;

[BinarySerializable]
public class DamageZoneEffectDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <Damage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <DamagePeriod>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <VelocityModifier>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsBlockSprint>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly bool <IsBlockJump>k__BackingField; //Field offset: 0x35

	public int Damage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long DamagePeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasDamage
	{
		 get { } //Length: 8
	}

	public bool HasVelocityModifier
	{
		 get { } //Length: 16
	}

	public bool IsBlockJump
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBlockSprint
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float VelocityModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public DamageZoneEffectDescription(string id, int index, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump) { }

	[CompilerGenerated]
	public int get_Damage() { }

	[CompilerGenerated]
	public long get_DamagePeriod() { }

	public bool get_HasDamage() { }

	public bool get_HasVelocityModifier() { }

	[CompilerGenerated]
	public bool get_IsBlockJump() { }

	[CompilerGenerated]
	public bool get_IsBlockSprint() { }

	[CompilerGenerated]
	public float get_VelocityModifier() { }

}

