namespace Game.Battle.UiUpdater;

public class CallsMarkersUpdaters : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public CallsMarkersUpdaters(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, MarksData<EntityMarkData> callMapMarkers, ShooterData shooterData, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

