namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponShotPattern
{
	[CompilerGenerated]
	private readonly float <MandatoryYaw>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <MandatoryPitch>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <RandomYaw>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <RandomPitch>k__BackingField; //Field offset: 0x1C

	public float MandatoryPitch
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float MandatoryYaw
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float RandomPitch
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float RandomYaw
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WeaponShotPattern(float mandatoryYaw = 0, float mandatoryPitch = 0, float randomYaw = 0, float randomPitch = 0) { }

	[CompilerGenerated]
	public float get_MandatoryPitch() { }

	[CompilerGenerated]
	public float get_MandatoryYaw() { }

	[CompilerGenerated]
	public float get_RandomPitch() { }

	[CompilerGenerated]
	public float get_RandomYaw() { }

}

