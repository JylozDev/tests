namespace Models.References.Cop;

[Extension]
public static class PoliceBadgeDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPoliceBadgeDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out PoliceBadgeDescription value0) { }

	[Extension]
	public static void WritePoliceBadgeDescription(IBinaryWriteStream stream0, PoliceBadgeDescription value) { }

}

