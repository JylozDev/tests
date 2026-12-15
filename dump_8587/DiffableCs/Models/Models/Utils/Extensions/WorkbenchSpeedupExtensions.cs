namespace Models.Utils.Extensions;

public static class WorkbenchSpeedupExtensions
{

	public static long CalculateDurationWithSpeedup(double baseDuration, float speedupPercent) { }

	public static long CalculateNewEndTsWhenSpeedupChanged(float oldSpeedupPercent, float newSpeedupPercent, long now, long oldEndTs, CargoWorkbenchTypeDescription cargoOpenWorkbenchType, SettlementBonusModel settlementBonusModel) { }

	public static long CalculateNewEndTsWhenSpeedupChanged(float oldSpeedupPercent, float newSpeedupPercent, long now, long oldEndTs) { }

	public static float GetSpeedupModifiers(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, SettlementBonusModel settlementBonusModel) { }

	public static float GetSpeedupModifiers(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel) { }

	public static float GetSpeedupModifiers(CargoChargeWorkbenchModel cargoChargeWorkbenchModel, SettlementBonusModel settlementBonusModel) { }

	public static float GetSpeedupModifiers(CargoProductionWorkbenchDescription cargoProductionWorkbenchDescription, SettlementBonusModel settlementBonusModel) { }

	public static float GetSpeedupModifiers(CargoWorkbenchTypeDescription cargoOpenWorkbenchType, SettlementBonusModel settlementBonusModel) { }

	public static float GetSpeedupModifiers(CargoChargeWorkbenchTypeDescription cargoChargeWorkbenchType, SettlementBonusModel settlementBonusModel) { }

	public static float GetUpgradesSpeedupModifiers(CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

}

