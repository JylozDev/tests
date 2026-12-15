namespace Models.References.Vehicle.Trunk;

[Extension]
public static class CarTrunkDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCarTrunkDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptionEnum, out CarTrunkDescription value0) { }

	[Extension]
	public static void WriteCarTrunkDescription(IBinaryWriteStream stream0, CarTrunkDescription value) { }

}

