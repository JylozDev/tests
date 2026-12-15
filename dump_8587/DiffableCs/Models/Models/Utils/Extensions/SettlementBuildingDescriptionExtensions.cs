namespace Models.Utils.Extensions;

[Extension]
public static class SettlementBuildingDescriptionExtensions
{

	[Extension]
	public static SettlementBuildingParams GetParams(SettlementBuildingDescription settlementBuilding, RealmVersion realmVersion) { }

	[Extension]
	public static bool TryGetParams(SettlementBuildingDescription settlementBuilding, RealmVersion realmVersion, out SettlementBuildingParams settlementBuildingParams) { }

}

