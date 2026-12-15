namespace Models.References.Character.FallDamage;

[BinarySerializable]
public class FallDamageConfig
{
	[CompilerGenerated]
	private readonly float <StartTrackVelocity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <DamageMinDistance>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <DamageMaxDistance>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MinDamage>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <MaxDamage>k__BackingField; //Field offset: 0x20

	public float DamageMaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float DamageMinDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int MaxDamage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MinDamage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float StartTrackVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public FallDamageConfig(float startTrackVelocity, float damageMinDistance, float damageMaxDistance, int minDamage, int maxDamage) { }

	[CompilerGenerated]
	public float get_DamageMaxDistance() { }

	[CompilerGenerated]
	public float get_DamageMinDistance() { }

	[CompilerGenerated]
	public int get_MaxDamage() { }

	[CompilerGenerated]
	public int get_MinDamage() { }

	[CompilerGenerated]
	public float get_StartTrackVelocity() { }

}

