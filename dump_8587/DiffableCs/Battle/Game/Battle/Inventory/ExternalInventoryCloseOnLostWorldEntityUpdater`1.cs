namespace Game.Battle.Inventory;

public class ExternalInventoryCloseOnLostWorldEntityUpdater : UpdaterPoolItem, IUpdater
{
	private Dictionary<Int32, T> _worldEntitiesCollectionModel; //Field offset: 0x0
	private IScreenModel _dialogModel; //Field offset: 0x0
	private int _entityId; //Field offset: 0x0

	public ExternalInventoryCloseOnLostWorldEntityUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ExternalInventoryCloseOnLostWorldEntityUpdater<T> Init(Dictionary<Int32, T> worldEntitiesCollectionModel, IScreenModel dialogModel, int entityId) { }

	protected virtual void OnUpdate() { }

}

