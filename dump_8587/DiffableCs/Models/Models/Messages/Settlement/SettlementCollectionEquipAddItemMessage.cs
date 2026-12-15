namespace Models.Messages.Settlement;

public class SettlementCollectionEquipAddItemMessage : SettlementCollectionAddItemMessage
{
	private readonly IPrimitiveData<EquipSlotDescription> _equipSlot; //Field offset: 0x38

	public EquipSlotDescription EquipSlotDescription
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SettlementCollectionEquipAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, EquipSlotDescription equipSlotDescription) { }

	public SettlementCollectionEquipAddItemMessage() { }

	public EquipSlotDescription get_EquipSlotDescription() { }

	public virtual string get_Type() { }

}

