namespace Game.Battle.LocationEffects;

public class BattleLocationEnvironmentUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BattleLocationEnvironmentUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, BattleScreenView battleScreenView, LocationScreenViewModel locationScreenViewModel, LocationViewDescriptions locationViewDescriptions, IRegisterDisposable registerDisposable, ShooterData shooterData, GlobalScreenContent globalScreenContent, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, string roomId) { }

	public override void Update() { }

}

