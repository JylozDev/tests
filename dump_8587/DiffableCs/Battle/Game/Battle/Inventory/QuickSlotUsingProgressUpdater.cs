namespace Game.Battle.Inventory;

public class QuickSlotUsingProgressUpdater : IUpdater
{
	private readonly IItemMoveContext _itemMoveContext; //Field offset: 0x10
	private readonly QuickSlotItemView _quickSlotItemView; //Field offset: 0x18
	private readonly InventoryProgressItemModel _inventoryProgressItemModel; //Field offset: 0x20
	private readonly QuickSlotDescription _quickSlotDescription; //Field offset: 0x28
	private float _lastProgress; //Field offset: 0x30

	public QuickSlotUsingProgressUpdater(IItemMoveContext itemMoveContext, QuickSlotItemView quickSlotItemView, InventoryProgressItemModel inventoryProgressItemModel, SelectedQuickSlotModel selectedQuickSlotModel, QuickSlotDescription quickSlotDescription) { }

	public override void Update() { }

}

