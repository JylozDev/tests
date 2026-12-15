namespace Models.Messages.Settlement;

public abstract class GarageSwapVehiclesMessage : Message
{
	private readonly IPrimitiveData<T> _first; //Field offset: 0x0
	private readonly IPrimitiveData<T> _second; //Field offset: 0x0
	private readonly BattleEntityIdData _entityId; //Field offset: 0x0

	public int EntityId
	{
		 get { } //Length: 60
	}

	public T First
	{
		 get { } //Length: 70
	}

	public T Second
	{
		 get { } //Length: 70
	}

	protected GarageSwapVehiclesMessage`1(ReadOnlyEnum<T> enum, int entityId, T first, T second) { }

	protected GarageSwapVehiclesMessage`1(ReadOnlyEnum<T> enum) { }

	public int get_EntityId() { }

	public T get_First() { }

	public T get_Second() { }

}

