namespace Models.Models.QuickSlots;

public class QuickSlotsModel
{
	private readonly IEquipSlotsModel _equipSlots; //Field offset: 0x10
	private readonly IPocketsModel _pockets; //Field offset: 0x18
	private readonly ContextMenuUseItemModel _contextMenuUseItemModel; //Field offset: 0x20
	private readonly IInventoryModel _inventoryModel; //Field offset: 0x28

	public QuickSlotsModel(IEquipSlotsModel equipSlots, IPocketsModel pockets, ContextMenuUseItemModel contextMenuUseItemModel, IInventoryModel inventoryModel) { }

	public bool TryGetItemModel(QuickSlotDescription slot, out IInventoryItemModel itemModel) { }

}

