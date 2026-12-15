namespace Models.References.Car;

[Extension]
public static class CarSlotDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCarSlotDescription(IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CarSlotDescription value0) { }

	[Extension]
	public static void WriteCarSlotDescription(IBinaryWriteStream stream0, CarSlotDescription value) { }

}

