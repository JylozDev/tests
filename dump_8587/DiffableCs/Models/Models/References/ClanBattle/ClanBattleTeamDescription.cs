namespace Models.References.ClanBattle;

public class ClanBattleTeamDescription : EnumItem
{
	private static readonly Enum<ClanBattleTeamDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly ClanBattleTeamDescription <Attacker>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly ClanBattleTeamDescription <Defender>k__BackingField; //Field offset: 0x10

	public static ClanBattleTeamDescription Attacker
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ClanBattleTeamDescription Defender
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<ClanBattleTeamDescription> Enum
	{
		 get { } //Length: 78
	}

	private static ClanBattleTeamDescription() { }

	private ClanBattleTeamDescription(string id) { }

	[CompilerGenerated]
	public static ClanBattleTeamDescription get_Attacker() { }

	[CompilerGenerated]
	public static ClanBattleTeamDescription get_Defender() { }

	public static ReadOnlyEnum<ClanBattleTeamDescription> get_Enum() { }

	public static ClanBattleTeamDescription GetOtherTeam(ClanBattleTeamDescription team) { }

}

