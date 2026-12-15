namespace Models.Models.LaunderingRules;

public static class CharacterLaunderingRules
{

	public static LaunderingState AddDirtyAmount(long now, int amount, CharacterLaunderingModel model, VipModel vipModel) { }

	public static LaunderingState GetState(long now, CharacterLaunderingModel model, VipModel vipModel) { }

	private static LaunderingState GetStateInternal(long toTs, LaunderingState state, int dirtyByPeriodModifier) { }

	public static long GetTimeToFullyLaunder(int dirtyAmount, VipModel vipModel, long now) { }

	public static int LimitCalcClearCash(int dirtyAmount) { }

	public static void RefreshState(long now, CharacterLaunderingModel model, VipModel vipModel) { }

}

