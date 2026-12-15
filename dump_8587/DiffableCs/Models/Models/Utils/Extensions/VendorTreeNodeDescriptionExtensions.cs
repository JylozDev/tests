namespace Models.Utils.Extensions;

[Extension]
public static class VendorTreeNodeDescriptionExtensions
{

	[Extension]
	public static VendorTreeNodeParams GetParams(VendorTreeNodeDescription node, RealmVersion realmVersion) { }

	[Extension]
	public static bool IsEnabled(VendorTreeNodeDescription node, RealmVersion realmVersion) { }

	[Extension]
	public static bool TryGetEnabledParams(VendorTreeNodeDescription node, RealmVersion realmVersion, out VendorTreeNodeParams nodeParams) { }

	[Extension]
	public static bool TryGetParams(VendorTreeNodeDescription node, RealmVersion realmVersion, out VendorTreeNodeParams nodeParams) { }

}

