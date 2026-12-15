namespace Models.Messages.Settlement;

public abstract class SettlementCollectionAddItemMessage : Message
{
	private readonly IPrimitiveData<CollectionItemSlotDescription> _collectionSlot; //Field offset: 0x20
	private readonly BattleEntityIdData _entityId; //Field offset: 0x28
	private readonly IPrimitiveData<CollectionTableSlotDescription> _collectionTableSlot; //Field offset: 0x30

	public CollectionItemSlotDescription CollectionItemSlotDescription
	{
		 get { } //Length: 181
	}

	public CollectionTableSlotDescription CollectionTableSlotDescription
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 60
	}

	protected SettlementCollectionAddItemMessage(int entityId, CollectionTableSlotDescription collectionItemTableSlotDescription, CollectionItemSlotDescription itemSlot) { }

	protected SettlementCollectionAddItemMessage() { }

	public CollectionItemSlotDescription get_CollectionItemSlotDescription() { }

	public CollectionTableSlotDescription get_CollectionTableSlotDescription() { }

	public int get_EntityId() { }

}

