namespace Models.Messages.Clan;

public class SendClanRequestMessage : Message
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

	public SendClanRequestMessage(string clanId) { }

	public SendClanRequestMessage() { }

	public string get_ClanId() { }

	public virtual string get_Type() { }

}

