namespace Models.Messages;

public class CheatSetPersonalDisconnectTimerMessage : Message
{
	private readonly IPrimitiveData<Int64> _time; //Field offset: 0x20

	public long Time
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetPersonalDisconnectTimerMessage(long time) { }

	public CheatSetPersonalDisconnectTimerMessage() { }

	public long get_Time() { }

	public virtual string get_Type() { }

}

