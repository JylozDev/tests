namespace Models.Messages.Settlement;

public class SettlementCollectionCreateRewardMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<CollectionTableSlotDescription> _collectionTableSlot; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 60
	}

	public CollectionTableSlotDescription SlotDescription
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SettlementCollectionCreateRewardMessage(int entityId, CollectionTableSlotDescription slotDescription) { }

	public SettlementCollectionCreateRewardMessage() { }

	public int get_EntityId() { }

	public CollectionTableSlotDescription get_SlotDescription() { }

	public virtual string get_Type() { }

}

