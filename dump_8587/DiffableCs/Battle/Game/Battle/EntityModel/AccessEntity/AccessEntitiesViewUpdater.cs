namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntitiesViewUpdater : IStoppedUpdater
{
	private readonly List<IStoppedUpdater> _updaters; //Field offset: 0x10

	public AccessEntitiesViewUpdater(IBuildingModel buildingModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, INow now, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

