namespace Models.Messages.Party;

public class StartPartyHubMessage : Message
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public StartPartyHubMessage() { }

	public virtual string get_Type() { }

}

