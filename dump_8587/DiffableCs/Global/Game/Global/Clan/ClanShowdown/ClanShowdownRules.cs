namespace Game.Global.Clan.ClanShowdown;

public static class ClanShowdownRules
{
	private const long _changeStartOffsetIndexRequestReserveTime = 3000; //Field offset: 0x0
	private static readonly Type _clanShowdownType; //Field offset: 0x0

	private static ClanShowdownRules() { }

	public static bool CanParticipateInClanBattle(GlobalModel globalModel, ProtectionContext protectionContext, ClanLocalization clanLocalization, PartyLocalization partyLocalization, out LocalizedString message) { }

	public static bool CanRequestChangeStartOffsetIndex(long now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset) { }

	public static TimeSpan GetAppointmentTime(int period, int offset, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset) { }

	public static TimeSpan GetNextAppointmentTime(long now, int offset, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig, long regionTsOffset) { }

	public static bool IsClanShowdownIconActive(ClanModel clanModel, GlobalNotificationModel globalNotificationModel, long now) { }

	public static bool TryGetClanShowdownTimeLeftToStart(ClanModel clanModel, long now, out long timeLeft, out ClanBattleCompetitorsTeamsSizeDescription teamSize) { }

}

