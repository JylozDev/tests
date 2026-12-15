namespace Game.Battle.CollectionDialog;

public class CollectionDialogTabsUpdater : UpdaterPoolItem, IUpdater
{
	private EnumValue<CollectionTableSlotDescription> _currentTab; //Field offset: 0x20
	private HashSet<CollectionTableSlotDescription> _availableCollectionTableSlots; //Field offset: 0x28
	private CollectionDialogView _view; //Field offset: 0x30
	private InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x38
	private List<CollectionTabView> _tabViews; //Field offset: 0x40

	public CollectionDialogTabsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionDialogTabsUpdater Init(EnumValue<CollectionTableSlotDescription> currentTab, ClickableItemsModel<CollectionTableSlotDescription> clickableItemsModel, HashSet<CollectionTableSlotDescription> availableCollectionTableSlots, CollectionDialogView view, InventoryItemViewDescriptions inventoryItemViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

