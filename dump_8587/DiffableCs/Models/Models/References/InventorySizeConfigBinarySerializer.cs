namespace Models.References;

[Extension]
public static class InventorySizeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadInventorySizeConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, out InventorySizeConfig value0) { }

	[Extension]
	public static void WriteInventorySizeConfig(IBinaryWriteStream stream0, InventorySizeConfig value) { }

}

