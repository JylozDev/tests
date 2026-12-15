namespace Models.Messages;

public class CheatSetDisconnectPlayersTimerMessage : Message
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

	public CheatSetDisconnectPlayersTimerMessage(long time) { }

	public CheatSetDisconnectPlayersTimerMessage() { }

	public long get_Time() { }

	public virtual string get_Type() { }

}

