namespace Game.Battle.CollectionDialog;

public class UpdateAvailableCollectionSlotsUpdater : UpdaterPoolItem, IUpdater
{
	private ICollectionTableModel _collectionTableModel; //Field offset: 0x20
	private HashSet<CollectionTableSlotDescription> _availableSlots; //Field offset: 0x28

	public UpdateAvailableCollectionSlotsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public UpdateAvailableCollectionSlotsUpdater Init(ICollectionTableModel collectionTableModel, HashSet<CollectionTableSlotDescription> availableSlots) { }

	protected virtual void OnUpdate() { }

}

