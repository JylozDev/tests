namespace Models.Messages.Settlement;

public class SettlementCollectionInventoryAddItemMessage : SettlementCollectionAddItemMessage
{
	private readonly IPrimitiveData<InventorySlotDescription> _inventorySlot; //Field offset: 0x38

	public InventorySlotDescription InventorySlotDescription
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SettlementCollectionInventoryAddItemMessage(int entityId, CollectionTableSlotDescription collectionTableSlotDescription, CollectionItemSlotDescription collectionItemSlotDescription, InventorySlotDescription inventorySlotDescription) { }

	public SettlementCollectionInventoryAddItemMessage() { }

	public InventorySlotDescription get_InventorySlotDescription() { }

	public virtual string get_Type() { }

}

