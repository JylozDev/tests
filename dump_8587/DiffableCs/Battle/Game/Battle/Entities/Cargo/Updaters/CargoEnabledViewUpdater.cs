namespace Game.Battle.Entities.Cargo.Updaters;

public class CargoEnabledViewUpdater : UpdaterPoolItem, IUpdater
{
	private CargoView _view; //Field offset: 0x20
	private EntityDataStateModel _dataState; //Field offset: 0x28

	public CargoEnabledViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CargoEnabledViewUpdater Init(CargoView view, EntityDataStateModel dataState) { }

	protected virtual void OnUpdate() { }

}

