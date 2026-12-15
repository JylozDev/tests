namespace Models.References.Cargo;

[Extension]
public static class CargoCarryTypeBinarySerializer
{

	[Extension]
	public static bool TryReadCargoCarryType(IBinaryReadStream stream, out CargoCarryType value) { }

	[Extension]
	public static void WriteCargoCarryType(IBinaryWriteStream stream, CargoCarryType value) { }

}

