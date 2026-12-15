namespace Models.Messages;

public class CheatSetVipMessage : Message
{
	private readonly IPrimitiveData<Int64> _milliseconds; //Field offset: 0x20

	public long Milliseconds
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetVipMessage(long milliseconds) { }

	public CheatSetVipMessage() { }

	public long get_Milliseconds() { }

	public virtual string get_Type() { }

}

