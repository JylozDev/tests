namespace Game.Battle.MapMarks;

public class MarkerCallUpdater : IUpdater
{
	private readonly EntityMarkModel _markModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private readonly BattleAlarmMarkersModel _alarmMarkersModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly MapBuildingsModel _mapBuildingsModel; //Field offset: 0x38
	private readonly ShooterData _shooterData; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48
	private long _ts; //Field offset: 0x50
	private int _entityId; //Field offset: 0x58

	public MarkerCallUpdater(EntityMarkModel markModel, IRegisterDisposable registerDisposable, IBattleEntitiesModel battleEntitiesModel, LocationDescription location, BattleAlarmMarkersModel alarmMarkersModel, INow now, MapBuildingsModel mapBuildingsModel, ShooterData shooterData) { }

	private void Dispose() { }

	private bool IsSafeDoorUnlocked(out LocationBuildingDescription building) { }

	public override void Update() { }

}

