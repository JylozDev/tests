namespace Game.Global;

public static class LocationNameRules
{

	public static void GetSettlementOwner(GlobalModel globalModel, long ownerPublicId, string ownerNickname, string ownerClanTag, string unknownOwner, out string ownerName, out string ownerTag) { }

	public static void GetSettlementOwner(GlobalModel globalModel, SectorDescription sector, SettlementDescription settlement, string unknownOwner, out string ownerName, out string ownerTag) { }

	public static string GetSettlementOwnerNickname(GlobalModel globalModel, SectorDescription sector, SettlementDescription settlement, string unknownOwner) { }

	private static bool IsSettlementOwnerKnown(GlobalModel globalModel, long ownerPublicId) { }

	private static bool TryGetClanMemberSettlementOwner(ClanModel clanModel, SectorDescription sector, SettlementDescription settlement, out string ownerName, out string ownerTag) { }

	private static bool TryGetKnownSettlementOwner(GlobalModel globalModel, SectorDescription sector, SettlementDescription settlement, out string ownerName, out string ownerTag) { }

	public static bool TryGetNameCity(LocationNameViewDescriptions locationNameViewDescriptions, LocationDescription locationDescription, out Text title, out LocalizedString subtitle) { }

	private static bool TryGetPartyMemberSettlementOwner(PartyModel partyModel, SectorDescription sector, SettlementDescription settlement, out string ownerName, out string ownerTag) { }

	public static bool TryGetSettlementDefaultName(SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, out LocalizedString title, out string suffix) { }

	public static bool TryGetSettlementName(RealmInfoModel realmInfoModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, out string settlementName) { }

	public static bool TryGetSettlementName(RealmInfoModel realmInfoModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, GameSettingsModel gameSettings, Text hiddenInfoLabel, out string settlementName) { }

	public static bool TryGetSettlementOwner(GlobalModel globalModel, SettlementModel settlementModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, string unknownOwner, out string ownerName, out string ownerTag) { }

	public static bool TryGetSettlementOwner(GlobalModel globalModel, SettlementModel settlementModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, string unknownOwner, Text hiddenInfoLabel, out string ownerName, out string ownerTag) { }

}

