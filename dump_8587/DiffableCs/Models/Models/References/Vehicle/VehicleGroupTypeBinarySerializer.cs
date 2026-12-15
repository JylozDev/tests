namespace Models.References.Vehicle;

[Extension]
public static class VehicleGroupTypeBinarySerializer
{

	[Extension]
	public static bool TryReadVehicleGroupType(IBinaryReadStream stream, out VehicleGroupType value) { }

	[Extension]
	public static void WriteVehicleGroupType(IBinaryWriteStream stream, VehicleGroupType value) { }

}

