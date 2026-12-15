namespace Models.Messages.Party;

public class LeavePartyMessage : Message
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public LeavePartyMessage() { }

	public virtual string get_Type() { }

}

