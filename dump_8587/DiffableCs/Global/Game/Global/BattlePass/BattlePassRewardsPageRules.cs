namespace Game.Global.BattlePass;

public static class BattlePassRewardsPageRules
{
	private static readonly List<BattlePassRewardId> _goToRewards; //Field offset: 0x0

	private static BattlePassRewardsPageRules() { }

	private static void FillByPage(IReadOnlyList<Int32> pageIndexes, int pageIndex, BattlePassRewardType type, List<BattlePassRewardId> rewards) { }

	public static void FillRewards(BattlePassDescription battlePass, int pageIndex, BattlePassRewardType type, List<BattlePassRewardId> rewards) { }

	private static void FillStarting(BattlePassDescription battlePass, List<BattlePassRewardId> rewards) { }

	public static int GetAvailableRewardsCount(BattlePassDescription battlePass, BattlePassModel model, BattlePassAwardsModel awards, int points) { }

	public static BattlePassRewardId GetGoToReward(BattlePassDescription battlePass, BattlePassModel model, BattlePassAwardsModel awards) { }

	public static int GetLastUnlockedPage(BattlePassDescription battlePass, BattlePassModel model, BattlePassAwardsModel awards) { }

	public static int GetPageIndex(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public static BattlePassPremiumRewardDescription GetPremiumReward(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public static ValueTuple<Int32, Int32> GetProgress(BattlePassDescription battlePass, int pageIndex, BattlePassModel model, BattlePassAwardsModel awards) { }

	public static BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePass, BattlePassRewardId reward, BattlePassModel model, BattlePassAwardsModel awards, int points, int spentPoints, bool canBuyItemRewards) { }

	public static bool HasFreeRewards(BattlePassDescription battlePass, int pageIndex) { }

	public static bool HasPremiumRewards(BattlePassDescription battlePass, int pageIndex) { }

	public static bool IsAvailable(BattlePassDescription battlePass, BattlePassRewardId reward, BattlePassModel model, BattlePassAwardsModel awards, int points, int spentPoints) { }

	public static bool IsItemReward(BattlePassRewardId reward) { }

	public static bool IsLastPage(BattlePassDescription battlePass, int pageIndex) { }

	public static bool IsLocking(BattlePassRewardRestriction restriction) { }

	public static bool IsNotAvailableHere(BattlePassRewardId reward, bool canBuyItemRewards) { }

	public static bool IsObtained(BattlePassDescription battlePass, BattlePassRewardId reward, BattlePassModel model, BattlePassAwardsModel awards) { }

	private static bool TryGetFirstNotObtained(BattlePassDescription battlePass, int pageIndex, BattlePassRewardType type, BattlePassModel model, BattlePassAwardsModel awards, out BattlePassRewardId reward) { }

}

