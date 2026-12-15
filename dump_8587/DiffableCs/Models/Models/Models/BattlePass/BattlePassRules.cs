namespace Models.Models.BattlePass;

public static class BattlePassRules
{

	public static bool CanBuyPremium(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel) { }

	public static bool CanBuyPremiumWithRewards(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool CanClaimFreeReward(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	private static bool CanClaimItemReward(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool CanClaimMainReward(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool CanClaimPremiumReward(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool CanClaimRepeatableReward(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel) { }

	public static bool ContainsSkin(BattlePassDescription battlePassDescription, IEnumItem skin) { }

	public static int GetClaimedPremiumRewardsCount(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	private static BattlePassRewardRestriction GetLockRestriction(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, int spentPoints) { }

	public static int GetPremiumRewardsCount(BattlePassDescription battlePassDescription) { }

	public static int GetPremiumWithRewardsFullPrice(BattlePassDescription battlePassDescription) { }

	public static int GetPremiumWithRewardsPrice(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static int GetPrice(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex) { }

	public static BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, int points, int spentPoints) { }

	public static int GetSpentPoints(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool IsBattlePassSkin(IEnumItem skin) { }

	public static bool IsMainRewardClaimed(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool IsMainRewardUnlocked(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool IsPageUnlocked(BattlePassDescription battlePassDescription, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel, int pageIndex) { }

	public static bool IsPageUnlocked(BattlePassDescription battlePassDescription, int spentPoints, int pageIndex) { }

	public static bool IsPremiumRewardClaimed(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool IsStartingRewardClaimed(BattlePassDescription battlePassDescription, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	private static bool IsUnlocked(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwardsModel) { }

	public static bool TryGetActiveBattlePass(long now, out BattlePassDescription battlePassDescription) { }

	private static bool TryGetLockablePageIndex(BattlePassDescription battlePassDescription, BattlePassRewardType type, int rewardIndex, out int pageIndex) { }

	public static bool TryGetPreviousBattlePass(long now, out BattlePassDescription battlePassDescription) { }

}

