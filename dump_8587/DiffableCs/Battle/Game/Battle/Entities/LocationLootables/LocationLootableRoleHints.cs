namespace Game.Battle.Entities.LocationLootables;

public static class LocationLootableRoleHints
{

	public static HashSet<PlayerRoleDescription> GetAvailableForUseRoles(ILootObjectModel lootObjectModel) { }

	public static void GetPlayerUnavailableTexts(UnavailableTargetActionsKeys keys, PlayerRoleDescription playerRole, ref LocalizedString notification, ref LocalizedString description) { }

	public static void GetUnavailableTexts(UnavailableTargetActionsKeys keys, HashSet<PlayerRoleDescription> availableForUseRoles, out LocalizedString notification, out LocalizedString description) { }

	public static bool IsAvailableForRobber(HashSet<PlayerRoleDescription> availableForUseRoles) { }

}

