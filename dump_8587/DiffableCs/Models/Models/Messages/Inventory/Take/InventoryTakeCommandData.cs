namespace Models.Messages.Inventory.Take;

public class InventoryTakeCommandData : CompositeData
{
	private readonly IPrimitiveData<Int32> _entityIdIndex; //Field offset: 0x20
	private readonly IPrimitiveData<InventoryTakeCommandTypeDescription> _type; //Field offset: 0x28
	private readonly IPrimitiveData<InventorySlotDescription> _fromSlot; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _toSlotIndex; //Field offset: 0x38
	private readonly IPrimitiveData<Int32> _count; //Field offset: 0x40

	public InventoryTakeCommandData() { }

	public InventoryTakeCommand Get() { }

	public void Set(InventoryTakeCommand command) { }

}

