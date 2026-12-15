namespace Game.Battle.CollectionDialog;

public class CollectionDialogRefreshUpdater : UpdaterPoolItem, IUpdater
{
	private CollectionDialogView _view; //Field offset: 0x20
	private ICollectionTableModel _collectionTableModel; //Field offset: 0x28
	private CollectionTable _currentInventoryModel; //Field offset: 0x30
	private INow _now; //Field offset: 0x38

	public CollectionDialogRefreshUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionDialogRefreshUpdater Init(CollectionDialogView view, ICollectionTableModel collectionTableModel, CollectionTable currentInventoryModel, INow now) { }

	protected virtual void OnUpdate() { }

}

