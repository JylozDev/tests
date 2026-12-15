namespace Models.References.Cargo;

[Extension]
public static class CargoConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCargoConfig(IBinaryReadStream stream0, out CargoConfig value0) { }

	[Extension]
	public static void WriteCargoConfig(IBinaryWriteStream stream0, CargoConfig value) { }

}

