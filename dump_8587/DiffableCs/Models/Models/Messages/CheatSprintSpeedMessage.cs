namespace Models.Messages;

public class CheatSprintSpeedMessage : Message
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

	public CheatSprintSpeedMessage(bool value) { }

	public CheatSprintSpeedMessage() { }

	public virtual string get_Type() { }

	public bool get_Value() { }

}

