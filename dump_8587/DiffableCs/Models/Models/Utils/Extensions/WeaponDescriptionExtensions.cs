namespace Models.Utils.Extensions;

[Extension]
public static class WeaponDescriptionExtensions
{

	[Extension]
	public static WeaponBaseDescription GetBase(WeaponDescription weaponDescription) { }

	[Extension]
	public static WeaponBaseDescription GetBase(WeaponDescription weaponDescription, WeaponComputedConfig weaponConfig) { }

	[Extension]
	public static InventoryItemDescription GetItem(WeaponDescription weaponDescription) { }

	[Extension]
	public static InventoryItemDescription GetItem(WeaponDescription weaponDescription, WeaponComputedConfig weaponConfig) { }

}

