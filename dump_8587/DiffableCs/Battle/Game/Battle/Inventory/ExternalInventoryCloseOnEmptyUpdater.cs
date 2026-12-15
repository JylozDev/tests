namespace Game.Battle.Inventory;

public class ExternalInventoryCloseOnEmptyUpdater : UpdaterPoolItem, IUpdater
{
	private BusySlotsModel _busySlotsModel; //Field offset: 0x20
	private InventoryDialogModel _dialogModel; //Field offset: 0x28
	private bool _wasEmptyWhenOpened; //Field offset: 0x30

	public ExternalInventoryCloseOnEmptyUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ExternalInventoryCloseOnEmptyUpdater Init(InventoryDialogModel dialogModel, BusySlotsModel busySlotsModel) { }

	protected virtual void OnUpdate() { }

}

