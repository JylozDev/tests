namespace Game.Global.RealmInfo;

[IsReadOnly]
public struct ClanConquestSectorModel
{
	private readonly RealmClanConquestSectorData _data; //Field offset: 0x0

	public int ClanBattleStartOffsetIndex
	{
		 get { } //Length: 145
	}

	public string ClanId
	{
		 get { } //Length: 81
	}

	public string ClanName
	{
		 get { } //Length: 81
	}

	public string ClanTag
	{
		 get { } //Length: 81
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 198
	}

	public bool HasClan
	{
		 get { } //Length: 105
	}

	public ClanConquestSectorModel(RealmClanConquestSectorData data) { }

	public int get_ClanBattleStartOffsetIndex() { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	public ClanEmblemDescription get_Emblem() { }

	public bool get_HasClan() { }

}

