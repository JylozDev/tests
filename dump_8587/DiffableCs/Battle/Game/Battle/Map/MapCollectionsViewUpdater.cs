namespace Game.Battle.Map;

public class MapCollectionsViewUpdater : IUpdater
{
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollection; //Field offset: 0x10
	private readonly MapCollectionsModel _mapCollectionsModel; //Field offset: 0x18
	private readonly IUpdater[] _panelsUpdater; //Field offset: 0x20

	public MapCollectionsViewUpdater(MapObjectivesPanelView view, MapDialogModel mapDialogModel, GatherSettlementCollectionsModel gatherSettlementCollection, WeaponSkinsModel weaponSkinsModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, PointerButtonsItemModel buttons) { }

	private int GetFirstLockSlotIndex() { }

	public override void Update() { }

}

