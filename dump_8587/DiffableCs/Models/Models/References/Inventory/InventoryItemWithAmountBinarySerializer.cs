namespace Models.References.Inventory;

[Extension]
public static class InventoryItemWithAmountBinarySerializer
{

	[Extension]
	public static bool TryReadInventoryItemWithAmount(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemWithAmount value0) { }

	[Extension]
	public static void WriteInventoryItemWithAmount(IBinaryWriteStream stream0, InventoryItemWithAmount value) { }

}

