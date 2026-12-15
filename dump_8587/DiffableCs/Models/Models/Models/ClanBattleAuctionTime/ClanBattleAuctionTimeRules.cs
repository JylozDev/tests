namespace Models.Models.ClanBattleAuctionTime;

public static class ClanBattleAuctionTimeRules
{

	public static bool CanChangeStartOffsetIndex(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static long GetBetsPhaseEndTs(int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static long GetClanBattleEndTs(int periodIndex, int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig, ClanBattlePhaseTimesConfig phaseTimesConfig, long regionTsOffset) { }

	public static long GetClanBattleStartTs(int periodIndex, int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static long GetClanBattleStartTsSincePeriodStart(int startOffsetIndex, ClanBattleAuctionPeriodConfig periodConfig) { }

	public static int GetPeriodIndex(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static long GetPeriodStartTs(int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static bool IsBetsPhaseActive(long now, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

	public static bool IsBetsPhaseActive(long now, int periodIndex, ClanBattleAuctionPeriodConfig periodConfig, long regionTsOffset) { }

}

