namespace Models.Messages;

public class CheatChangeDetentionPointsMessage : Message
{
	private readonly IPrimitiveData<Int32> _diffAmount; //Field offset: 0x20

	public int DiffAmount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatChangeDetentionPointsMessage(int amount) { }

	public CheatChangeDetentionPointsMessage() { }

	public int get_DiffAmount() { }

	public virtual string get_Type() { }

}

