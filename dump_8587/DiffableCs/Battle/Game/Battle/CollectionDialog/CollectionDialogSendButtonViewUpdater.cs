namespace Game.Battle.CollectionDialog;

public class CollectionDialogSendButtonViewUpdater : UpdaterPoolItem, IUpdater
{
	private CompositeButtonView _buttonView; //Field offset: 0x20
	private ICollectionTableModel _collectionTableModel; //Field offset: 0x28
	private EnumValue<CollectionTableSlotDescription> _collectionTableSlot; //Field offset: 0x30
	private HashSet<CollectionTableSlotDescription> _availableCollectionTableSlots; //Field offset: 0x38

	public CollectionDialogSendButtonViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CollectionDialogSendButtonViewUpdater Init(CompositeButtonView buttonView, ICollectionTableModel collectionTableModel, EnumValue<CollectionTableSlotDescription> collectionTableSlot, HashSet<CollectionTableSlotDescription> availableCollectionTableSlots) { }

	protected virtual void OnUpdate() { }

}

