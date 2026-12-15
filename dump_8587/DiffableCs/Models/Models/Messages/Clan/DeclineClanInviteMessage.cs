namespace Models.Messages.Clan;

public class DeclineClanInviteMessage : Message
{
	private readonly IPrimitiveData<String> _clanId; //Field offset: 0x20

	public string ClanId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public DeclineClanInviteMessage(string clanId) { }

	public DeclineClanInviteMessage() { }

	public string get_ClanId() { }

	public virtual string get_Type() { }

}

