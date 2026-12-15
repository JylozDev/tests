namespace Game.Battle.UiUpdater;

public class SecurityAlarmsUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public SecurityAlarmsUpdater(ReadOnlyEnum<LocationBuildingDescription> locationBuildingDescriptions, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationSecurityAlarmsData locationSecurityAlarmData, ShooterData shooterData, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

