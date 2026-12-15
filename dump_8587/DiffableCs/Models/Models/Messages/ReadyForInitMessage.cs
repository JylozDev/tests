namespace Models.Messages;

public class ReadyForInitMessage : Message
{
	private readonly IPrimitiveData<Boolean> _isReconnectToActiveSession; //Field offset: 0x20

	public bool IsReconnectToActiveSession
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ReadyForInitMessage(bool isReconnectToActiveSession) { }

	public ReadyForInitMessage() { }

	public bool get_IsReconnectToActiveSession() { }

	public virtual string get_Type() { }

}

