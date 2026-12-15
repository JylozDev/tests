namespace Models.References.Weapon;

public class WeaponComputedConfig
{
	private readonly Dictionary<WeaponDescription, WeaponBaseDescription> _baseByWeapon; //Field offset: 0x10
	private readonly Dictionary<WeaponBaseDescription, WeaponSkinDescription> _defaultSkins; //Field offset: 0x18
	private readonly Dictionary<WeaponBaseDescription, HashSet`1<WeaponSkinDescription>> _skinsByWeaponBase; //Field offset: 0x20
	private readonly Dictionary<WeaponDescription, InventoryItemDescription> _weaponItems; //Field offset: 0x28
	private readonly HashSet<WeaponSkinDescription> _emptyWeaponSkins; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <NotAvailableOnStartSkinsCount>k__BackingField; //Field offset: 0x38

	public int NotAvailableOnStartSkinsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public WeaponComputedConfig(References references) { }

	[CompilerGenerated]
	public int get_NotAvailableOnStartSkinsCount() { }

	public WeaponSkinDescription GetDefaultSkin(WeaponBaseDescription weaponBaseDescription) { }

	public HashSet<WeaponSkinDescription> GetSkinsByBase(WeaponBaseDescription weaponBaseDescription) { }

	public WeaponBaseDescription GetWeaponBase(WeaponDescription weapon) { }

	public InventoryItemDescription GetWeaponItem(WeaponDescription weapon) { }

}

