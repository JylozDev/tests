namespace Models.Messages;

public class CheatSetKinematicObjectsControllerStateChangeRequestMessage : Message
{
	private readonly IPrimitiveData<Int32> _kinematicObjectsControllerEntityId; //Field offset: 0x20

	public int KinematicObjectsControllerEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetKinematicObjectsControllerStateChangeRequestMessage(int kinematicObjectsControllerEntityId) { }

	public CheatSetKinematicObjectsControllerStateChangeRequestMessage() { }

	public int get_KinematicObjectsControllerEntityId() { }

	public virtual string get_Type() { }

}

