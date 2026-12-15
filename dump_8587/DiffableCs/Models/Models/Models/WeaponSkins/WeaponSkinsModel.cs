namespace Models.Models.WeaponSkins;

public class WeaponSkinsModel
{
	private readonly WeaponSkinsData _data; //Field offset: 0x10

	public WeaponSkinsModel(WeaponSkinsData data) { }

	public void Clear() { }

	public WeaponSkinDescription GetSelectedSkin(WeaponBaseDescription weaponBaseDescription) { }

	public void SelectSkin(WeaponSkinDescription weaponSkinDescription) { }

}

