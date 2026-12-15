namespace Game.Battle.Entities.Building.Updaters;

public class BuildingResetNotificationUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private const long _time = 15; //Field offset: 0x0
	private const long _period = 5; //Field offset: 0x0
	private const int _serverSecondsToClient = 1000; //Field offset: 0x0
	private BuildingResetTimeModel _resetTimeModel; //Field offset: 0x20
	private LocationBuildingDescription _description; //Field offset: 0x28
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private TimeModel _timeModel; //Field offset: 0x40
	private BattleScreenContent _battleScreenContent; //Field offset: 0x48
	private long _lastTs; //Field offset: 0x50
	private long _previousRestTime; //Field offset: 0x58

	public BuildingResetNotificationUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private bool GetIsRobberInsideBuilding(long restTime) { }

	public BuildingResetNotificationUpdater Init(BuildingResetTimeModel resetTimeModel, LocationBuildingDescription description, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, TimeModel timeModel, BattleScreenContent battleScreenContent) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

