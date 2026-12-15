namespace Game.Global.Achievement;

public static class AchievementRules
{

	private static void FillSkinCenterRewardList(IReadOnlyList<T> rewards, SkinCenterCellViewDescriptions<T, V> skinCenterCellViewDescriptions, List<ValueTuple`2<String, String>> resultList, Text commonTextLocalizedString) { }

	private static void FillSkinRewardsToPrefs(IReadOnlyList<T> rewards, UnlockedSkinsCategoryPrefsModel<T> unlockedSkinsPrefsModel) { }

	public static List<ValueTuple`2<String, String>> GetAchievementNotifications(AchievementDescription achievementDescription, GlobalScreenContent globalScreenContent) { }

	private static EmotionSlotDescription GetEmotionSlot(EmotionDescription emotion, SkinCenterModel skinCenterModel) { }

	public static LocalizedString GetSkinCenterRewardName(SkinCenterTab tab, string itemId, GlobalScreenContent globalScreenContent) { }

	public static void GetSkinCenterTarget(ImprisonmentAwardItemDescription reward, SkinCenterModel skinCenterModel, out SkinCenterTab tab, out string itemId) { }

	public static void MarkAchievementRewardsAsNewlyUnlocked(AchievementDescription achievement, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel) { }

}

