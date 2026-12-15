namespace Game.Global.BattlePass;

public static class BattlePassRewardsRowRules
{

	private static void Add(BattlePassRewardType type, int count, List<BattlePassRewardId> rewards) { }

	private static void AddReversed(BattlePassRewardType type, int count, List<BattlePassRewardId> rewards) { }

	public static void FillFree(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static void FillMain(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static void FillPagePremium(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static void FillPremium(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static void FillPremiumReversed(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static void FillStarting(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

}

