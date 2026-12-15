namespace Models.Messages;

public class CheatSetImprisonmentYearsMessage : Message
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public int Years
	{
		 get { } //Length: 70
	}

	public CheatSetImprisonmentYearsMessage(int amount) { }

	public CheatSetImprisonmentYearsMessage() { }

	public virtual string get_Type() { }

	public int get_Years() { }

}

