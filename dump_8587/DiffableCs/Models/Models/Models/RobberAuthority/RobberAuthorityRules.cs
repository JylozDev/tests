namespace Models.Models.RobberAuthority;

public static class RobberAuthorityRules
{

	public static RobberAuthorityLevelDescription CalculateLevel(int points, out int pointsWithinLevel) { }

	public static bool CheckRequiredLevel(RobberAuthorityLevelDescription currentLevel, RobberAuthorityLevelDescription requiredLevel) { }

	private static int GetLevelStartPoints(RobberAuthorityLevelDescription level) { }

	public static RobberAuthorityLevelDescription GetStartLevel(BattlePartyModeDescription battlePartyMode, int partySize) { }

	public static void SetStartPoints(RobberAuthorityModel model, BattlePartyModeDescription battlePartyMode, int partySize) { }

}

