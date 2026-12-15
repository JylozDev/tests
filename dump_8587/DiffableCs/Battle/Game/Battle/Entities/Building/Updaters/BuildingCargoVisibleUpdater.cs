namespace Game.Battle.Entities.Building.Updaters;

public class BuildingCargoVisibleUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private IBuildingCargoModel _cargoModel; //Field offset: 0x20
	private CargoView _view; //Field offset: 0x28

	public BuildingCargoVisibleUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuildingCargoVisibleUpdater Init(IBuildingCargoModel cargoModel, CargoView view) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

