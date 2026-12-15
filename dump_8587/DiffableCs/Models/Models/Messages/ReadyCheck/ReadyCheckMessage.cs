namespace Models.Messages.ReadyCheck;

public abstract class ReadyCheckMessage : Message
{
	private readonly IPrimitiveData<PartyReadyCheckStatusDescription> _status; //Field offset: 0x20

	public PartyReadyCheckStatusDescription Status
	{
		 get { } //Length: 181
	}

	protected ReadyCheckMessage(PartyReadyCheckStatusDescription status) { }

	protected ReadyCheckMessage() { }

	public PartyReadyCheckStatusDescription get_Status() { }

}

