namespace Models.Messages;

public class CheatSetEnabledPhysicsDebugMessage : Message
{
	private readonly IPrimitiveData<Boolean> _enable; //Field offset: 0x20

	public bool Enable
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetEnabledPhysicsDebugMessage(bool enable) { }

	public CheatSetEnabledPhysicsDebugMessage() { }

	public bool get_Enable() { }

	public virtual string get_Type() { }

}

