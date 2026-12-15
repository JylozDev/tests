namespace Models.References.Helicopter;

[Extension]
public static class HelicopterSlotDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadHelicopterSlotDescription(IBinaryReadStream stream0, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<HelicopterTrunkDescription> HelicopterTrunkDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out HelicopterSlotDescription value0) { }

	[Extension]
	public static void WriteHelicopterSlotDescription(IBinaryWriteStream stream0, HelicopterSlotDescription value) { }

}

