namespace Models.References.Vehicle.Trunk;

[Extension]
public static class HelicopterTrunkDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadHelicopterTrunkDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptionEnum, out HelicopterTrunkDescription value0) { }

	[Extension]
	public static void WriteHelicopterTrunkDescription(IBinaryWriteStream stream0, HelicopterTrunkDescription value) { }

}

