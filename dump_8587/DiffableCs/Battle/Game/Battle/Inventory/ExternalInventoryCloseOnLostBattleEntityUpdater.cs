namespace Game.Battle.Inventory;

public class ExternalInventoryCloseOnLostBattleEntityUpdater : UpdaterPoolItem, IUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private IScreenModel _dialogModel; //Field offset: 0x28
	private int _entityId; //Field offset: 0x30

	public ExternalInventoryCloseOnLostBattleEntityUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public ExternalInventoryCloseOnLostBattleEntityUpdater Init(IBattleEntitiesModel battleEntitiesModel, IScreenModel dialogModel, int entityId) { }

	protected virtual void OnUpdate() { }

}

