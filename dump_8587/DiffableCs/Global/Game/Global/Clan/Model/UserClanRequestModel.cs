namespace Game.Global.Clan.Model;

public class UserClanRequestModel
{
	private readonly RegionUserClanRequestData _data; //Field offset: 0x10

	public string ClanId
	{
		 get { } //Length: 79
	}

	public long ExpirationTs
	{
		 get { } //Length: 79
	}

	public UserClanRequestModel(RegionUserClanRequestData data) { }

	public string get_ClanId() { }

	public long get_ExpirationTs() { }

}

