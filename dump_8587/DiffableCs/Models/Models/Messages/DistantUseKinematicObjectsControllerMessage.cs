namespace Models.Messages;

public class DistantUseKinematicObjectsControllerMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public DistantUseKinematicObjectsControllerMessage(int entityId) { }

	public DistantUseKinematicObjectsControllerMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

