namespace Models.References.ClanBattle;

[Extension]
public static class ClanBattleConfigBinarySerializer
{

	[Extension]
	public static bool TryReadClanBattleConfig(IBinaryReadStream stream0, ReadOnlyEnum<ClanBattleTierDescription> ClanBattleTierDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out ClanBattleConfig value0) { }

	[Extension]
	public static void WriteClanBattleConfig(IBinaryWriteStream stream0, ClanBattleConfig value) { }

}

