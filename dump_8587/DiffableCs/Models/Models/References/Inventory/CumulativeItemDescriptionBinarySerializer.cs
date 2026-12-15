namespace Models.References.Inventory;

[Extension]
public static class CumulativeItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCumulativeItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out CumulativeItemDescription value0) { }

	[Extension]
	public static void WriteCumulativeItemDescription(IBinaryWriteStream stream0, CumulativeItemDescription value) { }

}

