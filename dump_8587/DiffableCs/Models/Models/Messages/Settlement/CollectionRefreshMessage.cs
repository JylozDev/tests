namespace Models.Messages.Settlement;

public class CollectionRefreshMessage : Message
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

	public CollectionRefreshMessage(int entityId, CollectionTableSlotDescription slotDescription) { }

	public CollectionRefreshMessage() { }

	public int get_EntityId() { }

	public CollectionTableSlotDescription get_SlotDescription() { }

	public virtual string get_Type() { }

}

