namespace Models.References.ClanBattle;

[Extension]
public static class ClanBattleAuctionConfigBinarySerializer
{

	[Extension]
	public static bool TryReadClanBattleAuctionConfig(IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out ClanBattleAuctionConfig value0) { }

	[Extension]
	public static void WriteClanBattleAuctionConfig(IBinaryWriteStream stream0, ClanBattleAuctionConfig value) { }

}

