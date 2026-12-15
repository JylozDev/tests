namespace Models.References.ClanBattle;

[Extension]
public static class ClanBattleTierDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadClanBattleTierDescription(IBinaryReadStream stream0, ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> ClanBattleCompetitorsTeamsSizeDescriptionEnum, out ClanBattleTierDescription value0) { }

	[Extension]
	public static void WriteClanBattleTierDescription(IBinaryWriteStream stream0, ClanBattleTierDescription value) { }

}

