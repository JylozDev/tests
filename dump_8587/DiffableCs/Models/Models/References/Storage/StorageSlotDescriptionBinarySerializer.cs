namespace Models.References.Storage;

[Extension]
public static class StorageSlotDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadStorageSlotDescription(IBinaryReadStream stream0, out StorageSlotDescription value0) { }

	[Extension]
	public static void WriteStorageSlotDescription(IBinaryWriteStream stream0, StorageSlotDescription value) { }

}

