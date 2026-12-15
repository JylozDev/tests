namespace Game.Battle.Inventory;

public class QuickSlotSelectedUpdater : IUpdater
{
	private readonly QuickSlotDescription _quickSlotDescription; //Field offset: 0x10
	private readonly IInventoryItemModel _itemModel; //Field offset: 0x18
	private readonly SelectedQuickSlotModel _selectedQuickSlotModel; //Field offset: 0x20
	private readonly LastQuickSlotModel _lastQuickSlotModel; //Field offset: 0x28
	private readonly IDurabilityModel _durabilityModel; //Field offset: 0x30
	private readonly IItemSelectedView _view; //Field offset: 0x38
	private readonly InventoryProgressItemModel _inventoryProgressItemModel; //Field offset: 0x40
	private readonly IItemMoveContext _itemMoveContext; //Field offset: 0x48
	private bool _isSelected; //Field offset: 0x50

	public QuickSlotSelectedUpdater(QuickSlotDescription quickSlotDescription, IInventoryItemModel itemModel, SelectedQuickSlotModel selectedQuickSlotModel, LastQuickSlotModel lastQuickSlotModel, IItemSelectedView view, InventoryProgressItemModel inventoryProgressItemModel, IItemMoveContext itemMoveContext) { }

	public override void Update() { }

}

