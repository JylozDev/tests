namespace Models.Utils.Extensions;

[Extension]
public static class SectorDescriptionExtensions
{

	[Extension]
	public static SectorParams GetParams(SectorDescription sector, RealmVersion realmVersion) { }

	[Extension]
	public static bool IsEnabled(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion) { }

	[Extension]
	public static bool IsEnabled(SectorDescription sector, RealmVersion realmVersion) { }

	[Extension]
	public static bool TryGetEnabledParams(SectorDescription sector, RealmVersion realmVersion, out SectorParams sectorParams, out TierParams tierParams) { }

	[Extension]
	public static bool TryGetEnabledParams(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out SectorParams sectorParams, out TierParams tierParams) { }

	[Extension]
	public static bool TryGetParams(SectorDescription sector, RealmVersion realmVersion, out SectorParams sectorParams) { }

}

