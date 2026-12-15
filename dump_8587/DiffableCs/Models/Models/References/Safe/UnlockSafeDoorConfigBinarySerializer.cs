namespace Models.References.Safe;

[Extension]
public static class UnlockSafeDoorConfigBinarySerializer
{

	[Extension]
	public static bool TryReadUnlockSafeDoorConfig(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out UnlockSafeDoorConfig value0) { }

	[Extension]
	public static void WriteUnlockSafeDoorConfig(IBinaryWriteStream stream0, UnlockSafeDoorConfig value) { }

}

