namespace Models.Messages;

public class CheatReduceIncomeDamageToOneMessage : Message
{
	private readonly IPrimitiveData<Boolean> _value; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public bool Value
	{
		 get { } //Length: 70
	}

	public CheatReduceIncomeDamageToOneMessage(bool value) { }

	public CheatReduceIncomeDamageToOneMessage() { }

	public virtual string get_Type() { }

	public bool get_Value() { }

}

