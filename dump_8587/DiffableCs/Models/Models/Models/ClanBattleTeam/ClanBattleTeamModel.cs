namespace Models.Models.ClanBattleTeam;

public class ClanBattleTeamModel
{
	private readonly ClanBattleTeamData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ClanBattleMembersModel <ClanBattleMembersModel>k__BackingField; //Field offset: 0x18

	public ClanBattleMembersModel ClanBattleMembersModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanEmblemDescription ClanEmblem
	{
		 get { } //Length: 195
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

	public ClanBattleTeamModel(ClanBattleTeamData data, ClanBattleTeamPositionsData clanBattleTeamPositionsData) { }

	[CompilerGenerated]
	public ClanBattleMembersModel get_ClanBattleMembersModel() { }

	public ClanEmblemDescription get_ClanEmblem() { }

	public string get_ClanId() { }

	public string get_ClanName() { }

	public string get_ClanTag() { }

	public void Set(string clanId, string clanName, string clanTag, ClanEmblemDescription clanEmblemDescription) { }

}

