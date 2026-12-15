namespace Models.Inventory.ItemActionModel;

public class PocketItemActionModel : IItemActionModel
{
	private IPocketSlotModel _slotModel; //Field offset: 0x10
	private SelectedQuickSlotModel _selectedQuickSlot; //Field offset: 0x18
	private QuickSlotSelectProgressModel _quickSlotSelectProgress; //Field offset: 0x20
	private ContextMenuUseItemModel _contextMenuUseItemModel; //Field offset: 0x28
	private ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x30
	private InventoryUseItemModel _inventoryUseItemModel; //Field offset: 0x38

	public override bool IsSlotBusy
	{
		 get { } //Length: 408
	}

	private bool IsUsed
	{
		private get { } //Length: 144
	}

	public IPocketSlotModel SlotModel
	{
		 get { } //Length: 5
	}

	public PocketItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public override bool get_IsSlotBusy() { }

	private bool get_IsUsed() { }

	public IPocketSlotModel get_SlotModel() { }

	private bool IsRememberedSlot() { }

	private bool IsSelectedSlot() { }

	private void MarkSelectedQuickSlotItemChanged() { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public bool TrySet(IPocketsModel pocketsModel, PocketSlotDescription slot, SelectedQuickSlotModel selectedQuickSlot, QuickSlotSelectProgressModel quickSlotSelectProgress, ContextMenuUseItemModel contextMenuUseItemModel, ItemActionProcessModel itemActionProcessModel, InventoryUseItemModel inventoryUseItemModel) { }

	public override void Unset() { }

}

