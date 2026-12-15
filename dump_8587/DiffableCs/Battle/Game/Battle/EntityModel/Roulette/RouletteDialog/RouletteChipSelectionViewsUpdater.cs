namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteChipSelectionViewsUpdater : IUpdater
{
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x18
	private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel; //Field offset: 0x20
	private readonly IInventoryModel _playerInventory; //Field offset: 0x28
	private readonly Dictionary<RouletteChipDescription, RouletteChipSelectionView> _selectionViews; //Field offset: 0x30
	private readonly RouletteSelectionView _emptySelectionView; //Field offset: 0x38
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x40
	private readonly HashSet<RouletteChipDescription> _changedChips; //Field offset: 0x48

	public RouletteChipSelectionViewsUpdater(RouletteDialogModel dialogModel, GroupsInventoryItemsModel groupsInventoryItemsModel, ChangedSlotsInventoryModel changedSlotsInventoryModel, IInventoryModel playerInventory, Dictionary<RouletteChipDescription, RouletteChipSelectionView> selectionViews, RouletteSelectionView emptySelectionView, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	private void TryAddToChangeQueue(InventoryItemDescription wasValue) { }

	public override void Update() { }

	private void UpdateChipCount(RouletteChipDescription chipDescription, RouletteChipSelectionView selectionView) { }

	private void UpdateChipSelect(RouletteChipDescription description, RouletteChipSelectionView selectionView) { }

}

