namespace Game.Global.Clan.Model;

public class ClanInviteModel
{
	private readonly RegionUserClanInviteData _data; //Field offset: 0x10

	public string ClanId
	{
		 get { } //Length: 79
	}

	public string ClanName
	{
		 get { } //Length: 79
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 79
	}

	public long ExpirationTs
	{
		 get { } //Length: 79
	}

	public bool HasInvite
	{
		 get { } //Length: 152
	}

	public string Tag
	{
		 get { } //Length: 79
	}

	public string UserName
	{
		 get { } //Length: 79
	}

	public ClanInviteModel(RegionUserClanInviteData data) { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public ClanEmblemDescription get_Emblem() { }

	public long get_ExpirationTs() { }

	public bool get_HasInvite() { }

	public string get_Tag() { }

	public string get_UserName() { }

}

