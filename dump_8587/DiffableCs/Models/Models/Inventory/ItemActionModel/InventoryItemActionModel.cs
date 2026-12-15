namespace Models.Inventory.ItemActionModel;

public class InventoryItemActionModel : IItemActionModel
{
	private IInventoryModel _inventoryModel; //Field offset: 0x10
	private IInventorySlotModel _slotModel; //Field offset: 0x18
	private WeaponReloadModel _reloadModel; //Field offset: 0x20
	private SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x28
	private ContextMenuUseItemModel _contextMenuUseItemModel; //Field offset: 0x30
	private QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x38
	private InventoryUseItemModel _inventoryUseItemModel; //Field offset: 0x40
	private ReloadParamsModel _reloadParamsModel; //Field offset: 0x48
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x50
	private ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x58
	private readonly UnlockSafeDoorConfig _unlockSafeDoorConfig; //Field offset: 0x60
	private readonly InventoryItemDescription _evictPriceItem; //Field offset: 0x68

	public IInventoryModel InventoryModel
	{
		 get { } //Length: 5
	}

	public override bool IsSlotBusy
	{
		 get { } //Length: 801
	}

	private bool IsUsed
	{
		private get { } //Length: 225
	}

	public IInventorySlotModel SlotModel
	{
		 get { } //Length: 5
	}

	public InventoryItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public IInventoryModel get_InventoryModel() { }

	public override bool get_IsSlotBusy() { }

	private bool get_IsUsed() { }

	public IInventorySlotModel get_SlotModel() { }

	private bool IsDrillInProgress() { }

	private bool IsLockedByEvictModel() { }

	private bool IsLockedByRaidDefenseModel() { }

	private bool IsLockedBySetDrillModel() { }

	private bool IsLockedByUnlockModel() { }

	private bool IsMiniDrillInProgress() { }

	private bool IsSelectedSlot() { }

	private void MarkSelectedQuickSlotItemChanged() { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	private void StopReload() { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public bool TrySet(IInventoryModel inventoryModel, InventorySlotDescription slot, WeaponReloadModel reloadModel, SelectedQuickSlotModel selectedQuickSlot, ContextMenuUseItemModel contextMenuUseItemModel, QuickSlotSelectProgressModel quickSlotSelectProgress, InventoryUseItemModel inventoryUseItemModel, ReloadParamsModel reloadParamsModel, WorldEntitiesModel worldEntitiesModel, ProlongedInteractionModel prolongedInteractionModel) { }

	public override void Unset() { }

}

