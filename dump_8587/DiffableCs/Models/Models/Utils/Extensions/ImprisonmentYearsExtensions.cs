namespace Models.Utils.Extensions;

public static class ImprisonmentYearsExtensions
{

	public static ValueTuple<Int32, Int32, Int32> CalculateGrantedYears(int sessionYears, int bonusYears, int dailyEarnedYears, int realmEarnedYears, int currentYears) { }

	public static int CalculatePrisonEnterTypeYears(PrisonEnterTypeDescription prisonEnterType) { }

	public static int CalculateRealmAssetsYears(int realmAssetsTotalValue) { }

	public static int CalculateYearsForRealmSession(PrisonEnterTypeDescription prisonEnterType, int realmAssetsTotalValue) { }

}

