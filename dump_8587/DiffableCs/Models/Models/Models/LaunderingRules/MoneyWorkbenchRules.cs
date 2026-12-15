namespace Models.Models.LaunderingRules;

public static class MoneyWorkbenchRules
{

	public static LaunderingState AddDirtyAmount(long now, int amount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses launderingBonuses) { }

	public static void CutLaunderingCable(long now, PlotModel plotModel, LaunderingCableModel cableModel) { }

	public static int GetCurrentDirtyCashPerTick(int dirtyAmount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now) { }

	public static float GetDirtyCashPerPeriodUpgradesModifier(IMoneyWorkbenchModel model) { }

	public static int GetLaunderingCablePenalty(IMoneyWorkbenchModel model) { }

	public static LaunderingState GetState(long now, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses) { }

	public static LaunderingState GetState(long now, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, int modifierPercentOffset) { }

	private static LaunderingState GetStateInternal(long toTs, LaunderingState state, int dirtyByPeriodModifier) { }

	public static long GetTimeToFullyLaunder(int dirtyAmount, IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now) { }

	public static int GetTotalModifierPercent(IMoneyWorkbenchModel model, MoneyWorkbenchLaunderingBonuses bonuses, long now) { }

	public static int LimitCalcClearCash(int dirtyAmount, int limit) { }

	public static void RefreshMoneyWorkbenchState(long now, PlotModel plotModel) { }

	public static void RepairLaunderingCable(long now, PlotModel plotModel, LaunderingCableModel cableModel) { }

	public static bool TrySyncVip(long now, PlotModel plotModel, long vipEndTs) { }

}

