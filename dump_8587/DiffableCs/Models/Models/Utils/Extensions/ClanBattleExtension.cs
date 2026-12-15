namespace Models.Utils.Extensions;

public static class ClanBattleExtension
{

	public static LocationDescription GetClanBattleLocation(ClanConquestObjectTypeDescription clanConquestObjectType) { }

	public static ClanBattleTierDescription GetClanBattleTier(SectorDescription sector, ClanConquestObjectTypeDescription clanConquestObject) { }

	public static ClanBattleTierDescription GetClanBattleTier(SectorDescription sector) { }

	public static ClanBattleTierDescription GetClanBattleTier(ClanConquestObjectTypeDescription clanConquestObject) { }

	public static LocationClanBattleConquestObjectDescription GetLocationClanBattleConquestObject(LocationDescription locationDescription, ClanBattleModel clanBattleModel) { }

	public static bool IsInTeamClan(RegionUserClanModel clanModel, ClanBattleTeamDescription team, ClanBattleClanData defenseClan, ClanBattleClanData attackClan) { }

	public static bool TryGetLocationClanBattleConquestObject(LocationDescription locationDescription, ClanBattleModel clanBattleModel, out LocationClanBattleConquestObjectDescription locationClanBattleConquestObjectDescription) { }

}

