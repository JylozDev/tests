namespace Game.Global.BattlePass;

public static class BattlePassSkinRules
{
	private static readonly HashSet<IEnumItem> _skins; //Field offset: 0x0
	private static bool _wasInit; //Field offset: 0x8

	private static BattlePassSkinRules() { }

	private static void AddSkin(IEnumItem skin) { }

	private static void AddSkins(BattlePassPremiumRewardDescription reward) { }

	private static void FillSkins() { }

	private static bool IsActiveBattlePassSkin(IEnumItem skin, long now) { }

	public static bool IsBattlePassSkin(IEnumItem skin) { }

	public static bool IsUnavailableBattlePassSkin(IEnumItem skin, long now) { }

	public static bool TryGetActiveReward(IEnumItem skin, long now, out BattlePassRewardId reward) { }

	private static bool TryGetReward(IReadOnlyList<BattlePassPremiumRewardDescription> rewards, BattlePassRewardType type, IEnumItem skin, out BattlePassRewardId reward) { }

}

