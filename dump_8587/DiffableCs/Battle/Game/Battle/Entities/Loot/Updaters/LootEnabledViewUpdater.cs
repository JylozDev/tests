namespace Game.Battle.Entities.Loot.Updaters;

public class LootEnabledViewUpdater : UpdaterPoolItem, IUpdater
{
	private LootEntityView _view; //Field offset: 0x20
	private EntityDataStateModel _dataState; //Field offset: 0x28

	public LootEnabledViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootEnabledViewUpdater Init(LootEntityView view, EntityDataStateModel dataState) { }

	protected virtual void OnUpdate() { }

}

