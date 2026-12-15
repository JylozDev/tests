namespace Game.Battle;

public class SecurityAlarmMarkerUpdater : IUpdater
{
	private readonly LocationBuildingDescription _buildingDescription; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly LocationSecurityAlarmsData _locationSecurityAlarmsData; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ShooterData _shooterData; //Field offset: 0x30
	private readonly BattleAlarmMarkersModel _battleAlarmMarkersModel; //Field offset: 0x38
	private long _endTs; //Field offset: 0x40
	private bool _isVisible; //Field offset: 0x48
	private IMarkerModel _markerModel; //Field offset: 0x50
	private CompassAlarmMarkerModel _compassMarkerModel; //Field offset: 0x58

	public SecurityAlarmMarkerUpdater(LocationBuildingDescription buildingDescription, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationSecurityAlarmsData locationSecurityAlarmsData, ShooterData shooterData, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private bool IsSafeDoorUnlocked() { }

	public override void Update() { }

}

