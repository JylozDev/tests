namespace Models.Models.SettlementBonus;

public class SettlementBonusModel
{
	private readonly SectorDescription _sector; //Field offset: 0x10
	private readonly SettlementDescription _settlement; //Field offset: 0x18
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x20
	private readonly RealmVersion _realmVersion; //Field offset: 0x28

	public SettlementBonusModel(SectorDescription sector, SettlementDescription settlement, ISettlementHelperModel settlementHelperModel, RealmVersion realmVersion) { }

	public bool TryGetBonus(out IReadOnlyList<SettlementBuildingBonusDescription>& bonuses) { }

	public bool TryGetSettlerBonus(long publicId, out IReadOnlyList<SettlementBuildingBonusDescription>& bonuses) { }

}

