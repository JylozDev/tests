namespace Game.Global.Party;

public class PartyIncomingInviteModel
{
	private readonly UserPartyInviteData _userPartyInviteData; //Field offset: 0x10

	public string ClanTag
	{
		 get { } //Length: 79
	}

	public long EndTs
	{
		 get { } //Length: 79
	}

	public bool IsExist
	{
		 get { } //Length: 86
	}

	public string Nickname
	{
		 get { } //Length: 79
	}

	public string PartyId
	{
		 get { } //Length: 79
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public PartyIncomingInviteModel(UserPartyInviteData userPartyInviteData) { }

	public string get_ClanTag() { }

	public long get_EndTs() { }

	public bool get_IsExist() { }

	public string get_Nickname() { }

	public string get_PartyId() { }

	public long get_PublicId() { }

}

