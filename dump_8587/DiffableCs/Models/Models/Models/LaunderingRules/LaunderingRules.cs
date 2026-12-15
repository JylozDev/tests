namespace Models.Models.LaunderingRules;

public static class LaunderingRules
{
	private const int _maxClearCashAmount = 2147483647; //Field offset: 0x0

	public static LaunderingState AddDirtyAmount(long now, int amount, LaunderingState oldState, int maxDirtyCashAmount) { }

	private static int CalcDirtyCashPerTick(int dirtyByPeriodBase, int bonusPercent) { }

	private static ValueTuple<Int32, Int32> GetBonusAndThreshold(int dirtyAmount) { }

	public static int GetBonusByDirtyAmount(int dirtyAmount) { }

	public static int GetCurrentDirtyCashPerTick(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier) { }

	private static ValueTuple<Int64, Int32> GetLaunderingProgress(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, bool useDirtyAmountBonus, long maxTicks) { }

	public static int GetRestDirtyAmount(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, long ticks) { }

	public static int GetRestDirtyAmountWithoutDirtyAmountBonus(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier, long ticks) { }

	public static LaunderingState GetState(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, long tickPeriod, float dirtyToCleanCashModifier) { }

	private static LaunderingState GetState(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, bool useDirtyAmountBonus, long tickPeriod, float dirtyToCleanCashModifier) { }

	public static LaunderingState GetStateWithoutDirtyAmountBonus(long now, int dirtyAmount, int cleanAmount, long lastTickTs, int dirtyByPeriodBase, int dirtyByPeriodModifier, long tickPeriod, float dirtyToCleanCashModifier) { }

	public static long GetTicksToFullyLaunder(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier) { }

	public static long GetTicksToFullyLaunderWithoutDirtyAmountBonus(int dirtyAmount, int dirtyByPeriodBase, int dirtyByPeriodModifier) { }

	public static bool IsWorking(int dirtyAmount) { }

	public static int LimitCalcClearCash(int dirtyAmount, int limit, float dirtyToCleanCashModifier) { }

}

