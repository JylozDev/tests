namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponShotPatternDescription : MyEnumItem
{
	public const int MaxPatternsPerShot = 8; //Field offset: 0x0
	[CompilerGenerated]
	private readonly WeaponShotPattern[] <Patterns>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x28

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public WeaponShotPattern[] Patterns
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponShotPatternDescription(string id, int index, WeaponShotPattern[] patterns) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public WeaponShotPattern[] get_Patterns() { }

}

