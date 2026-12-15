namespace Models.Messages.Laundering;

public class LaunderingSetActiveMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _active; //Field offset: 0x28

	public bool Active
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public LaunderingSetActiveMessage(int entityId, bool active) { }

	public LaunderingSetActiveMessage() { }

	public bool get_Active() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

