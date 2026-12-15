namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponCharacterSpeedDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly CharacterSpeed <Value>k__BackingField; //Field offset: 0x20

	public CharacterSpeed Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponCharacterSpeedDescription(string id, int index, CharacterSpeed value) { }

	[CompilerGenerated]
	public CharacterSpeed get_Value() { }

}

