namespace Models.Messages;

public class CheatChangeWantedPointsMessage : Message
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x20

	public int Amount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatChangeWantedPointsMessage(int amount) { }

	public CheatChangeWantedPointsMessage() { }

	public int get_Amount() { }

	public virtual string get_Type() { }

}

