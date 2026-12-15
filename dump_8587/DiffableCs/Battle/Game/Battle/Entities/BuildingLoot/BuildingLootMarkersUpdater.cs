namespace Game.Battle.Entities.BuildingLoot;

public class BuildingLootMarkersUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BuildingLootMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, BuildingLootModel model, BuildingLootView view, BuildingLootViewDescription viewDescription, MarkerViewDescriptions markerDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

