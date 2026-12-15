namespace Models.Messages.Settlement;

public class SettlementCollectionPocketAddItemMessage : SettlementCollectionAddItemMessage
{
	private readonly IPrimitiveData<PocketSlotDescription> _pocketSlot; //Field offset: 0x38

	public PocketSlotDescription PocketSlotDescription
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SettlementCollectionPocketAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, PocketSlotDescription pocketSlotDescription) { }

	public SettlementCollectionPocketAddItemMessage() { }

	public PocketSlotDescription get_PocketSlotDescription() { }

	public virtual string get_Type() { }

}

