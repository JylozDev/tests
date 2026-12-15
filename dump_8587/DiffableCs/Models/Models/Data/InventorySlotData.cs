namespace Models.Data;

public class InventorySlotData : PrimitiveData<InventorySlot>
{
	[Nullable(1)]
	private static readonly IPrimitiveSerializer<InventorySlot> _inventorySlotserializer; //Field offset: 0x0

	private static InventorySlotData() { }

	public InventorySlotData() { }

}

