namespace Models.References.Collection;

[Extension]
public static class CollectionConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCollectionConfig(IBinaryReadStream stream0, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionEnum, out CollectionConfig value0) { }

	[Extension]
	public static void WriteCollectionConfig(IBinaryWriteStream stream0, CollectionConfig value) { }

}

