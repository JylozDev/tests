namespace Models.Inventory.ItemActionModel;

public class EquipItemActionModel : IItemActionModel
{
	private EquipSlotDescription _slot; //Field offset: 0x10
	private IAmmoModel _ammoModel; //Field offset: 0x18
	private IEquipSlotModel _slotModel; //Field offset: 0x20
	private EquipSlotsDelaysModel _equipSlotsDelays; //Field offset: 0x28
	private QuickSlotsModel _quickSlots; //Field offset: 0x30
	private SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x38
	private QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x40
	private ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x48
	private IInventoryModel _inventory; //Field offset: 0x50
	private IPocketsModel _pockets; //Field offset: 0x58
	private ContextMenuUseItemModel _contextMenuUseItemModel; //Field offset: 0x60
	private InventoryUseItemModel _inventoryUseItemModel; //Field offset: 0x68
	private WeaponReloadModel _weaponReloadModel; //Field offset: 0x70
	private ReloadParamsModel _reloadParamsModel; //Field offset: 0x78
	private ItemInHandsModel _itemInHandsModel; //Field offset: 0x80
	private ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x88

	public IInventoryModel InventoryModel
	{
		 get { } //Length: 5
	}

	private bool IsInventoryItemUsing
	{
		private get { } //Length: 137
	}

	private bool IsRepairingVest
	{
		private get { } //Length: 558
	}

	public override bool IsSlotBusy
	{
		 get { } //Length: 366
	}

	public IPocketsModel PocketsModel
	{
		 get { } //Length: 5
	}

	public IEquipSlotModel SlotModel
	{
		 get { } //Length: 5
	}

	public EquipItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	private bool CheckUnequipBackpack() { }

	private bool CheckUnequipBelt() { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public IInventoryModel get_InventoryModel() { }

	private bool get_IsInventoryItemUsing() { }

	private bool get_IsRepairingVest() { }

	public override bool get_IsSlotBusy() { }

	public IPocketsModel get_PocketsModel() { }

	public IEquipSlotModel get_SlotModel() { }

	private bool IsRememberedSlot() { }

	private bool IsSelectedSlot() { }

	private void MarkSelectedQuickSlotItemChanged() { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	private void StopReload() { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	private bool TryGetUsedItem(out InventoryItemDescription item) { }

	public bool TrySet(IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotDescription slot, QuickSlotsModel quickSlots, SelectedQuickSlotModel selectedQuickSlot, QuickSlotSelectProgressModel quickSlotSelectProgress, ProlongedInteractionModel prolongedInteractionModel, IInventoryModel inventory, IPocketsModel pockets, ContextMenuUseItemModel contextMenuUseItemModel, InventoryUseItemModel inventoryUseItemModel, WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel, ItemInHandsModel itemInHandsModel, ItemActionProcessModel itemActionProcessModel, EquipSlotsDelaysModel equipSlotsDelays) { }

	public override void Unset() { }

}

