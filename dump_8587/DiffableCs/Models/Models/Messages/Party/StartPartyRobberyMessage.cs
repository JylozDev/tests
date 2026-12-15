namespace Models.Messages.Party;

public class StartPartyRobberyMessage : Message
{
	private readonly IPrimitiveData<LocationDescription> _description; //Field offset: 0x20

	public LocationDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public StartPartyRobberyMessage(LocationDescription description) { }

	public StartPartyRobberyMessage() { }

	public LocationDescription get_Description() { }

	public virtual string get_Type() { }

}

