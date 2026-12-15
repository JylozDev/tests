namespace Game.Battle.Entities.VehicleLoot;

public class VehicleLootEnabledViewUpdater : UpdaterPoolItem, IUpdater
{
	private VehicleLootView _view; //Field offset: 0x20
	private EntityDataStateModel _dataState; //Field offset: 0x28

	public VehicleLootEnabledViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleLootEnabledViewUpdater Init(VehicleLootView view, EntityDataStateModel dataState) { }

	protected virtual void OnUpdate() { }

}

