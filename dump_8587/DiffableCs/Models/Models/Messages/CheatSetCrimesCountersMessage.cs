namespace Models.Messages;

public class CheatSetCrimesCountersMessage : Message
{
	private readonly IPrimitiveData<Int32> _killsCount; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _exchangedCargoCount; //Field offset: 0x28

	public int ExchangedCargoCount
	{
		 get { } //Length: 70
	}

	public int KillsCount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCrimesCountersMessage(int killsCount, int exchangedCargoCount) { }

	public CheatSetCrimesCountersMessage() { }

	public int get_ExchangedCargoCount() { }

	public int get_KillsCount() { }

	public virtual string get_Type() { }

}

