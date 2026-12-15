namespace Game.Battle.UiUpdater;

public class RequirementItemsMarkersUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public RequirementItemsMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void AddRequirementMarker(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, Vector3 position, List<IUpdater> updaterList, InventoryItemDescription requirementItem, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

