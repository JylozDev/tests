namespace Models.Utils.Extensions;

public static class SettlementBonusExtensions
{

	public static bool TryGetSettlementBonuses(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out IReadOnlyList<SettlementBuildingBonusDescription>& settlementBonuses) { }

	public static bool TryGetSettlementDefensePointsBonus(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out SettlementBuildingDefensePointsBonusDescription defensePointsBonus) { }

}

