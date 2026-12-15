namespace Game.Battle.CollectionDialog;

public class CollectionSlotsDataUpdater : UpdaterPoolItem, IUpdater
{
	private CollectionInventoryModel _collectionInventoryModel; //Field offset: 0x20
	private ICollectionTableModel _collectionModel; //Field offset: 0x28
	private EnumValue<CollectionTableSlotDescription> _collectionTableSlot; //Field offset: 0x30
	private CollectionDescription _wasCollection; //Field offset: 0x38

	public CollectionSlotsDataUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionSlotsDataUpdater Init(CollectionInventoryModel collectionInventoryModel, ICollectionTableModel collectionModel, EnumValue<CollectionTableSlotDescription> collectionTableSlot) { }

	protected virtual void OnUpdate() { }

	private void UpdateSlots() { }

	private void UpdateSlotsHasCount() { }

}

