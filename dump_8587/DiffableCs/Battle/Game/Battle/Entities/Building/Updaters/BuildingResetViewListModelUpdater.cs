namespace Game.Battle.Entities.Building.Updaters;

public class BuildingResetViewListModelUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private BuildingResetTimeModel _resetTimeModel; //Field offset: 0x20
	private LocationBuildingDescription _description; //Field offset: 0x28
	private TimeModel _timeModel; //Field offset: 0x30
	private ResetBuildingsListModel _resetBuildingsListModel; //Field offset: 0x38
	private long _lastResetTimeTs; //Field offset: 0x40

	public BuildingResetViewListModelUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuildingResetViewListModelUpdater Init(BuildingResetTimeModel resetTimeModel, LocationBuildingDescription description, ResetBuildingsListModel resetBuildingsListModel, TimeModel timeModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

