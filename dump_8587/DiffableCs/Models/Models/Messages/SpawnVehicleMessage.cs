namespace Models.Messages;

public abstract class SpawnVehicleMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 70
	}

	protected SpawnVehicleMessage(int entityId) { }

	protected SpawnVehicleMessage() { }

	public int get_EntityId() { }

}

