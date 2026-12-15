namespace Models.References.Vehicle.Settings;

[Extension]
public static class VehicleConfigBinarySerializer
{

	[Extension]
	public static bool TryReadVehicleConfig(IBinaryReadStream stream0, out VehicleConfig value0) { }

	[Extension]
	public static void WriteVehicleConfig(IBinaryWriteStream stream0, VehicleConfig value) { }

}

