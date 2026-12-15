namespace Models.References.Settlement;

[Extension]
public static class EvictConfigBinarySerializer
{

	[Extension]
	public static bool TryReadEvictConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out EvictConfig value0) { }

	[Extension]
	public static void WriteEvictConfig(IBinaryWriteStream stream0, EvictConfig value) { }

}

