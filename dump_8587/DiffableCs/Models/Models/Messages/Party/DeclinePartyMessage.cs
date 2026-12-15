namespace Models.Messages.Party;

public class DeclinePartyMessage : Message
{
	private readonly IPrimitiveData<String> _partyId; //Field offset: 0x20

	public string PartyId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public DeclinePartyMessage(string partyId) { }

	public DeclinePartyMessage() { }

	public string get_PartyId() { }

	public virtual string get_Type() { }

}

