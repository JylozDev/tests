namespace Game.Global.Party;

public class PartyInviteModel
{
	private readonly PartyInviteData _partyInviteData; //Field offset: 0x10

	public bool IsExist
	{
		 get { } //Length: 86
	}

	public string Nickname
	{
		 get { } //Length: 79
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public PartyInviteModel(PartyInviteData partyInviteData) { }

	public bool get_IsExist() { }

	public string get_Nickname() { }

	public long get_PublicId() { }

}

