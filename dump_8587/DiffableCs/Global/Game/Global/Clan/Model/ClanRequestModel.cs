namespace Game.Global.Clan.Model;

public class ClanRequestModel
{
	private ClanRequestData _data; //Field offset: 0x10

	public long ExpirationTs
	{
		 get { } //Length: 79
	}

	public bool HasRequest
	{
		 get { } //Length: 86
	}

	public string Name
	{
		 get { } //Length: 79
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public ClanRequestModel(ClanRequestData data) { }

	public long get_ExpirationTs() { }

	public bool get_HasRequest() { }

	public string get_Name() { }

	public long get_PublicId() { }

	public void Set(ClanRequestData data) { }

}

