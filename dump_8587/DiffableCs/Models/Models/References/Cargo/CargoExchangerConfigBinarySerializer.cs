namespace Models.References.Cargo;

[Extension]
public static class CargoExchangerConfigBinarySerializer
{

	[Extension]
	public static bool TryReadCargoExchangerConfig(IBinaryReadStream stream0, out CargoExchangerConfig value0) { }

	[Extension]
	public static void WriteCargoExchangerConfig(IBinaryWriteStream stream0, CargoExchangerConfig value) { }

}

