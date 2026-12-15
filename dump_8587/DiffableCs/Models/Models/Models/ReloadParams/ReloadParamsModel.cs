namespace Models.Models.ReloadParams;

public class ReloadParamsModel
{
	private readonly IEquipSlotsModel _equipSlots; //Field offset: 0x10
	private readonly IEquipAmmoModel _equipAmmo; //Field offset: 0x18
	private readonly IInventoryModel _inventoryModel; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _isBackground; //Field offset: 0x28
	private readonly IPrimitiveData<InventorySlotDescription> _ammoInventorySlot; //Field offset: 0x30
	private readonly IPrimitiveData<InventorySlotDescription> _weaponInventorySlot; //Field offset: 0x38
	private readonly IPrimitiveData<EquipSlotDescription> _weaponEquipSlot; //Field offset: 0x40

	public InventorySlotDescription AmmoInventorySlot
	{
		 get { } //Length: 70
	}

	public bool IsAmmoSourceSpecified
	{
		 get { } //Length: 83
	}

	public bool IsBackground
	{
		 get { } //Length: 70
	}

	public EquipSlotDescription WeaponEquipSlot
	{
		 get { } //Length: 181
	}

	public InventorySlotDescription WeaponInventorySlot
	{
		 get { } //Length: 70
	}

	public ReloadParamsModel(IPrimitiveModel<Boolean> isBackground, IPrimitiveData<InventorySlotDescription> ammoInventorySlot, IPrimitiveData<InventorySlotDescription> weaponInventorySlot, IPrimitiveData<EquipSlotDescription> weaponEquipSlot, IEquipSlotsModel equipSlots, IEquipAmmoModel equipAmmo, IInventoryModel inventoryModel) { }

	public InventorySlotDescription get_AmmoInventorySlot() { }

	public bool get_IsAmmoSourceSpecified() { }

	public bool get_IsBackground() { }

	public EquipSlotDescription get_WeaponEquipSlot() { }

	public InventorySlotDescription get_WeaponInventorySlot() { }

	public IInventoryModel GetAmmoInventory() { }

	public WeaponDescription GetWeapon() { }

	public IAmmoModel GetWeaponAmmo() { }

	public bool HasAmmo() { }

	public void SetParams(bool isBackground, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot) { }

	public bool TryGetAmmoSlot(out IInventorySlotModel ammoSlotModel) { }

	public void UnsetParams() { }

}

