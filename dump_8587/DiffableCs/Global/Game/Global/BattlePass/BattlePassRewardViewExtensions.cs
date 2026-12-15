namespace Game.Global.BattlePass;

[Extension]
public static class BattlePassRewardViewExtensions
{

	[Extension]
	public static LocalizedString GetDescription(BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent) { }

	private static EmotionSlotDescription GetEmotionSlot(EmotionDescription emotion, SkinCenterModel skinCenterModel) { }

	[Extension]
	public static Sprite GetIcon(BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static Sprite GetIcon(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static IconFitState GetIconFit(BattlePassFreeRewardDescription reward) { }

	[Extension]
	public static LocalizedString GetName(BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static LocalizedString GetName(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static RarityItem GetRarity(BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static RarityItem GetRarity(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent) { }

	[Extension]
	public static SizeState GetSize(BattlePassPremiumRewardDescription reward) { }

	[Extension]
	public static SizeState GetSize(BattlePassFreeRewardDescription reward) { }

	[Extension]
	public static ISkinCenterCellViewDescription GetSkinCell(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent) { }

	[Extension]
	private static bool IsWeapon(BattlePassFreeRewardDescription reward) { }

	[Extension]
	public static bool TryGetDescription(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent, out LocalizedString description) { }

	[Extension]
	public static bool TryGetSkinCenterTab(BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, SkinCenterModel skinCenterModel, out SkinCenterTab tab) { }

}

