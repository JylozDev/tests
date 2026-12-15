namespace Models.Utils.Extensions;

[Extension]
public static class TierDescriptionExtensions
{

	[Extension]
	public static TierParams GetParams(TierDescription tier, RealmVersion realmVersion) { }

	[Extension]
	public static bool IsEnabled(TierDescription tier, RealmVersion realmVersion) { }

	[Extension]
	public static bool TryGetParams(TierDescription tier, RealmVersion realmVersion, out TierParams tierParams) { }

}

