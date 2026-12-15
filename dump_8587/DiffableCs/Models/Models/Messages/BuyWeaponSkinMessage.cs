namespace Models.Messages;

public class BuyWeaponSkinMessage : Message
{
	private readonly IPrimitiveData<WeaponSkinDescription> _weaponSkin; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public WeaponSkinDescription WeaponSkin
	{
		 get { } //Length: 181
	}

	public BuyWeaponSkinMessage(WeaponSkinDescription weaponSkin) { }

	public BuyWeaponSkinMessage() { }

	public virtual string get_Type() { }

	public WeaponSkinDescription get_WeaponSkin() { }

}

