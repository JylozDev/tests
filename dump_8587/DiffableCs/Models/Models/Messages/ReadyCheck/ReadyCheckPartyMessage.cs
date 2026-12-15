namespace Models.Messages.ReadyCheck;

public class ReadyCheckPartyMessage : ReadyCheckMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ReadyCheckPartyMessage(PartyReadyCheckStatusDescription status) { }

	public ReadyCheckPartyMessage() { }

	public virtual string get_Type() { }

}

