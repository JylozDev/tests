namespace Game.Battle.Map;

public class MapCollectionInputUpdater : IUpdater
{
	private readonly MapObjectivesModel _mapObjectivesModel; //Field offset: 0x10
	private readonly BattleUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly CollectionTableSlotDescription _slot; //Field offset: 0x20
	private readonly IUpdater _updater; //Field offset: 0x28

	public MapCollectionInputUpdater(MapObjectivesModel mapObjectivesModel, MapObjectivesPanelView view, BattleUISoundModel uiSoundModel, CollectionTableSlotDescription slot) { }

	private void OnClickQuestCategoryVisible() { }

	public override void Update() { }

}

