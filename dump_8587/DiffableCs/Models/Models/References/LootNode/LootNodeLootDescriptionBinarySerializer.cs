namespace Models.References.LootNode;

[Extension]
public static class LootNodeLootDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLootNodeLootDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out LootNodeLootDescription value0) { }

	[Extension]
	public static void WriteLootNodeLootDescription(IBinaryWriteStream stream0, LootNodeLootDescription value) { }

}

