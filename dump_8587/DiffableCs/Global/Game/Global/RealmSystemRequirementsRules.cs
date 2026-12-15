namespace Game.Global;

public static class RealmSystemRequirementsRules
{

	public static List<RealmSystemRequirement> GetRequirements(RealmTypeDescription realmType, RealmSystemRequirementsViewDescription description) { }

	public static bool Has(AntiCheatCommonClientSystemConfig flag, AntiCheatCommonClientSystemConfig systemConfig) { }

	public static bool IsCurrentRealmMet(GlobalModel globalModel) { }

	public static bool IsMet(RealmTypeDescription realmType, AntiCheatCommonClientSystemConfig systemConfig) { }

	private static bool IsMet(bool isRequired, AntiCheatCommonClientSystemConfig flag, AntiCheatCommonClientSystemConfig systemConfig) { }

}

