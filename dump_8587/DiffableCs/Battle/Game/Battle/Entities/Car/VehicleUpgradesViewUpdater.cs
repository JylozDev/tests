namespace Game.Battle.Entities.Car;

public class VehicleUpgradesViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public VehicleUpgradesViewUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, int entityId, CarEntityModel carModel, PlotCarModel plotCarModel, CarEntityView carEntityView, ITargetSubsystem targetSubsystem, BattleScreenContent content, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

