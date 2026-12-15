namespace Game.Battle.Achievement;

public static class AchievementStickerRules
{

	private static void AddReward(AchievementStickerView view, IdentifiedProperty<T> property, ReadOnlyEnum<T> skins, List<String> ids, List<ImprisonmentAwardItemDescription> rewards) { }

	private static AchievementSticker CreateSticker(AchievementStickerView view) { }

	public static AchievementSticker[] CreateStickers(AchievementStickerView[] views) { }

	public static ImprisonmentAwardItemDescription GetReward(AchievementSticker sticker, SkinCenterModel skinCenterModel) { }

	public static AchievementSticker GetSticker(AchievementSticker[] stickers, string id) { }

	public static bool IsRewardClaimed(AchievementSticker sticker, PlayerBattleModel playerBattleModel) { }

}

