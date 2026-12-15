namespace Models.Utils.Extensions;

public static class ForceExitBattleExtension
{

	public static IReadOnlyList<UserTargetBattleDescription> GetTargetBattles(PlayerRoleDescription role, CharacterDeathModel deathModel) { }

	private static bool HasAvailableTargetBattle(IReadOnlyList<UserTargetBattleDescription> targetBattles, BattleModeDescription battleMode, bool isPlayerHasPlot, bool isPlayerSelfSettlement) { }

	public static bool IsValidTargetBattle(UserTargetBattleDescription targetBattle, IReadOnlyList<UserTargetBattleDescription> targetBattles, BattleModeDescription battleMode, bool isPlayerHasPlot, bool isPlayerSelfSettlement) { }

}

