namespace Models.References.Collection;

[Extension]
public static class CollectionRequiredItemBinarySerializer
{

	[Extension]
	public static bool TryReadCollectionRequiredItem(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionRequiredItem value0) { }

	[Extension]
	public static void WriteCollectionRequiredItem(IBinaryWriteStream stream0, CollectionRequiredItem value) { }

}

