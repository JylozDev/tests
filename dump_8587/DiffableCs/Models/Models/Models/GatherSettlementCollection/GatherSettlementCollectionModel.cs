namespace Models.Models.GatherSettlementCollection;

public class GatherSettlementCollectionModel
{
	private readonly IPrimitiveData<CollectionDescription> _collection; //Field offset: 0x10
	private readonly ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> _countPerSlot; //Field offset: 0x18
	private readonly HashSet<InventoryItemDescription> _requiredItems; //Field offset: 0x20

	public CollectionDescription CollectionDescription
	{
		 get { } //Length: 70
	}

	public GatherSettlementCollectionModel(IPrimitiveData<CollectionDescription> collection, ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> countPerSlot) { }

	public CollectionDescription get_CollectionDescription() { }

	public int GetItemCount(CollectionItemSlotDescription slotDescription) { }

	public bool IsRequiredForCollection(InventoryItemDescription item) { }

	public void UpdateCache() { }

}

