namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSpreadDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly WeaponSpread <Value>k__BackingField; //Field offset: 0x20

	public WeaponSpread Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponSpreadDescription(string id, int index, WeaponSpread value) { }

	[CompilerGenerated]
	public WeaponSpread get_Value() { }

}

