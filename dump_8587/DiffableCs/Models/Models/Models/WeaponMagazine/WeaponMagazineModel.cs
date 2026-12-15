namespace Models.Models.WeaponMagazine;

public class WeaponMagazineModel
{
	private readonly IWeaponModel _weaponModel; //Field offset: 0x10
	private readonly IEquipAmmoModel _equipAmmo; //Field offset: 0x18
	private readonly SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x20

	private IAmmoModel Ammo
	{
		private get { } //Length: 119
	}

	public int Amount
	{
		 get { } //Length: 79
		 set { } //Length: 96
	}

	public WeaponMagazineModel(IWeaponModel weaponModel, IEquipAmmoModel equipAmmo, SelectedQuickSlotModel selectedQuickSlot) { }

	private IAmmoModel get_Ammo() { }

	public int get_Amount() { }

	public bool IsEmpty() { }

	public bool IsFull() { }

	public void set_Amount(int value) { }

}

