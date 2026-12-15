namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleTierDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<ClanBattleCompetitorsTeamsSizeDescription> <TeamSizeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ClanBattlePhaseTimesConfig <PhaseTimesConfig>k__BackingField; //Field offset: 0x28

	public ClanBattlePhaseTimesConfig PhaseTimesConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleCompetitorsTeamsSizeDescription TeamSize
	{
		 get { } //Length: 37
	}

	public Func<ClanBattleCompetitorsTeamsSizeDescription> TeamSizeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTierDescription(string id, int index, Func<ClanBattleCompetitorsTeamsSizeDescription> teamSizeFunc, ClanBattlePhaseTimesConfig phaseTimesConfig) { }

	[CompilerGenerated]
	public ClanBattlePhaseTimesConfig get_PhaseTimesConfig() { }

	public ClanBattleCompetitorsTeamsSizeDescription get_TeamSize() { }

	[CompilerGenerated]
	public Func<ClanBattleCompetitorsTeamsSizeDescription> get_TeamSizeFunc() { }

}

