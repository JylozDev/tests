namespace Models.Messages.Settlement;

public abstract class GarageUnsetVehicleMessage : Message
{
	private readonly IPrimitiveData<T> _slot; //Field offset: 0x0
	private readonly BattleEntityIdData _entityId; //Field offset: 0x0

	public int EntityId
	{
		 get { } //Length: 60
	}

	public T Slot
	{
		 get { } //Length: 70
	}

	protected GarageUnsetVehicleMessage`1(ReadOnlyEnum<T> enum, int entityId, T slot) { }

	protected GarageUnsetVehicleMessage`1(ReadOnlyEnum<T> enum) { }

	public int get_EntityId() { }

	public T get_Slot() { }

}

