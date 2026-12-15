namespace Models.Messages;

public abstract class SelectForSummonAndSpawnVehicleSlotMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x0
	private readonly IPrimitiveData<T> _slot; //Field offset: 0x0

	public int EntityId
	{
		 get { } //Length: 70
	}

	public T Slot
	{
		 get { } //Length: 70
	}

	protected SelectForSummonAndSpawnVehicleSlotMessage`1(ReadOnlyEnum<T> enum, int entityId, T slot) { }

	protected SelectForSummonAndSpawnVehicleSlotMessage`1(ReadOnlyEnum<T> enum) { }

	public int get_EntityId() { }

	public T get_Slot() { }

}

