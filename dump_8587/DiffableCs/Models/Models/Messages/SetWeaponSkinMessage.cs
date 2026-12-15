namespace Models.Messages;

public class SetWeaponSkinMessage : Message
{
	private readonly IPrimitiveData<WeaponSkinDescription> _weaponSkin; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public WeaponSkinDescription WeaponSkin
	{
		 get { } //Length: 70
	}

	public SetWeaponSkinMessage(WeaponSkinDescription weaponSkin) { }

	public SetWeaponSkinMessage() { }

	public virtual string get_Type() { }

	public WeaponSkinDescription get_WeaponSkin() { }

}

