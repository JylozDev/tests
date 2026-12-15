namespace Models.Utils.Extensions;

public static class SettlementTaxExtensions
{
	private static readonly Random _random; //Field offset: 0x0

	private static SettlementTaxExtensions() { }

	public static int CalculateSettlementPurchaseTaxAmount(SectorDescription sectorDescription, int purchasePrice, RealmVersion realmVersion) { }

	public static int CalculateSettlementTaxAmount(ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, int clearCashAmount, RealmVersion realmVersion) { }

	public static float CalculateSettlementTaxModifier(ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, RealmVersion realmVersion) { }

	public static int CalculateTaxAmount(int clearCashAmountBeforeTax, float taxModifier) { }

	public static int GenerateSettlementTaxBonus(SectorDescription sectorDescription, RealmVersion realmVersion) { }

	public static ValueTuple<Int32, Int32> RecalculateSettlementCashDataForTs(long ts, int cashLockedAmount, long cashLockEndTs, int cashAmount) { }

}

