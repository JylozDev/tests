namespace Models.Messages.Laundering;

public class LaunderingTakeDirtyMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28

	public int Amount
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

	public LaunderingTakeDirtyMessage(int entityId, int amount) { }

	public LaunderingTakeDirtyMessage() { }

	public int get_Amount() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

