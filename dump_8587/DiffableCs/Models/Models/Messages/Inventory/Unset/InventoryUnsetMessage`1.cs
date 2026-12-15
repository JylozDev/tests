namespace Models.Messages.Inventory.Unset;

public abstract class InventoryUnsetMessage : Message, IInventoryUnsetMessage, IMessage, IData
{
	private readonly IPrimitiveData<T> _slot; //Field offset: 0x0

	public T Slot
	{
		 get { } //Length: 70
	}

	protected InventoryUnsetMessage`1(ReadOnlyEnum<T> enum, T slot) { }

	protected InventoryUnsetMessage`1(ReadOnlyEnum<T> enum) { }

	public T get_Slot() { }

}

