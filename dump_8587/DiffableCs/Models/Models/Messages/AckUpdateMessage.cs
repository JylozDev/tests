namespace Models.Messages;

public class AckUpdateMessage : Message
{
	private readonly IPrimitiveData<Int64> _worldStateIndex; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public long WorldStateIndex
	{
		 get { } //Length: 70
	}

	public AckUpdateMessage() { }

	public virtual string get_Type() { }

	public long get_WorldStateIndex() { }

	public void SetIndex(long index) { }

}

