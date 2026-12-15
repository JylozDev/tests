namespace Models.Models.Vip;

public static class VipRules
{

	public static int ApplyBonusPercent(int value, int bonusPercent) { }

	public static int ApplyCopRewardBonus(int copSalaryAmount, VipModel vipModel, long now) { }

	public static int ApplyPrisonConversionValueBonus(int realmAssetsValue, bool isVipActive) { }

	public static long GetEndTs(long now, long currentEndTs, long durationMs) { }

	public static long GetLaunderingBonusTicks(long vipEndTs, long now, long tickPeriod) { }

	public static int GetLaunderingSpeedBonusPercent(long vipEndTs, long now) { }

	public static bool TryGetLaunderingBonusEndTs(long lastTickTs, long now, long vipEndTs, out long bonusEndTs) { }

}

