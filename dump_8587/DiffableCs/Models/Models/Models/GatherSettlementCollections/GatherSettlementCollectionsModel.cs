namespace Models.Models.GatherSettlementCollections;

public class GatherSettlementCollectionsModel
{
	[CompilerGenerated]
	private readonly Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> <Slots>k__BackingField; //Field offset: 0x10

	public Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GatherSettlementCollectionsModel(ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> data) { }

	[CompilerGenerated]
	public Dictionary<CollectionTableSlotDescription, GatherSettlementCollectionModel> get_Slots() { }

	public bool IsRequiredForCollection(InventoryItemDescription item) { }

}

