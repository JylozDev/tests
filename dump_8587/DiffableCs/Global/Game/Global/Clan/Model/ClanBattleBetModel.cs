namespace Game.Global.Clan.Model;

public class ClanBattleBetModel
{
	private readonly ClanBattleBetData _data; //Field offset: 0x10

	public int Amount
	{
		 get { } //Length: 79
	}

	public string ClanId
	{
		 get { } //Length: 79
	}

	public string ClanName
	{
		 get { } //Length: 79
	}

	public string ClanTag
	{
		 get { } //Length: 79
	}

	public bool HasClan
	{
		 get { } //Length: 86
	}

	public bool IsActive
	{
		 get { } //Length: 79
	}

	public int PeriodIndex
	{
		 get { } //Length: 79
	}

	public int StartOffsetIndex
	{
		 get { } //Length: 79
	}

	public ClanBattleBetModel(ClanBattleBetData data) { }

	public int get_Amount() { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	public bool get_HasClan() { }

	public bool get_IsActive() { }

	public int get_PeriodIndex() { }

	public int get_StartOffsetIndex() { }

}

