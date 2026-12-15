namespace Models.References;

[Extension]
public static class InventoryItemsPriceDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadInventoryItemsPriceDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemsPriceDescription value0) { }

	[Extension]
	public static void WriteInventoryItemsPriceDescription(IBinaryWriteStream stream0, InventoryItemsPriceDescription value) { }

}

