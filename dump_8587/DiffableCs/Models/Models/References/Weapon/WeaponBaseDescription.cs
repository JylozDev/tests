namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponBaseDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<WeaponDescription>> <WeaponsLazy>k__BackingField; //Field offset: 0x20

	public WeaponDescription DefaultWeapon
	{
		 get { } //Length: 121
	}

	public IReadOnlyList<WeaponDescription> Weapons
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<WeaponDescription>> WeaponsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponBaseDescription(string id, int index, Lazy<IReadOnlyList`1<WeaponDescription>> weaponsLazy) { }

	public WeaponDescription get_DefaultWeapon() { }

	public IReadOnlyList<WeaponDescription> get_Weapons() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<WeaponDescription>> get_WeaponsLazy() { }

}

