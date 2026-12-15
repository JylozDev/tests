namespace Game.Battle.Map;

public class MapCollectionPanelStateUpdater : IUpdater
{
	private readonly MapCollectionPanelView _collectionPanelView; //Field offset: 0x10
	private readonly MapObjectivesModel _mapObjectivesModel; //Field offset: 0x18
	private readonly GatherSettlementCollectionsModel _gatherSettlementCollections; //Field offset: 0x20
	private readonly MapCollectionsModel _collectionsModel; //Field offset: 0x28
	private readonly CollectionTableSlotDescription _slotDescription; //Field offset: 0x30
	private readonly int _slotIndex; //Field offset: 0x38

	public MapCollectionPanelStateUpdater(MapCollectionPanelView collectionPanelView, MapDialogModel mapDialogModel, GatherSettlementCollectionsModel gatherSettlementCollections, MapCollectionsModel collectionsModel, CollectionTableSlotDescription slotDescription) { }

	private CollectionPanelState GetState() { }

	public override void Update() { }

}

