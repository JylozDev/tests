namespace Models.References.Inventory;

public class WeaponPreset
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <WeaponFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <AmmoStacksCount>k__BackingField; //Field offset: 0x18

	public int AmmoStacksCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public InventoryItemDescription Weapon
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> WeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponPreset(Func<InventoryItemDescription> weaponFunc, int ammoStacksCount) { }

	[CompilerGenerated]
	public int get_AmmoStacksCount() { }

	public InventoryItemDescription get_Weapon() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_WeaponFunc() { }

}

