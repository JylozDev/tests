namespace Game.Battle.Entities.Car;

public class CarTrunkUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public CarTrunkUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IPlotCarModel plotCarModel, CarEntityModel carModel, BreachStateEntityModel breachStateEntityModel, CarInventoryModel carInventoryModel, CarEntityView view, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

