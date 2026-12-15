namespace Models.Messages;

public class CheatShotDebugInfoMessage : Message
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

	public CheatShotDebugInfoMessage(bool enable) { }

	public CheatShotDebugInfoMessage() { }

	public bool get_Enable() { }

	public virtual string get_Type() { }

}

