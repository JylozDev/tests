namespace Models.Messages;

public class ClaimImprisonmentAwardMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _index; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 70
	}

	public int Index
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ClaimImprisonmentAwardMessage(int entityId, int index) { }

	public ClaimImprisonmentAwardMessage() { }

	public int get_EntityId() { }

	public int get_Index() { }

	public virtual string get_Type() { }

}

