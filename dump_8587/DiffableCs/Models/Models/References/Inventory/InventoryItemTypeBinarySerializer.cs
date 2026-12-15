namespace Models.References.Inventory;

[Extension]
public static class InventoryItemTypeBinarySerializer
{

	[Extension]
	public static bool TryReadInventoryItemType(IBinaryReadStream stream, out InventoryItemType value) { }

	[Extension]
	public static void WriteInventoryItemType(IBinaryWriteStream stream, InventoryItemType value) { }

}

