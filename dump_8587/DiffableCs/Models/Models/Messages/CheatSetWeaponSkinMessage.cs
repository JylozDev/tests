namespace Models.Messages;

public class CheatSetWeaponSkinMessage : Message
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

	public CheatSetWeaponSkinMessage(WeaponSkinDescription weaponSkin) { }

	public CheatSetWeaponSkinMessage() { }

	public virtual string get_Type() { }

	public WeaponSkinDescription get_WeaponSkin() { }

}

