namespace Models.Models.Roulette;

[Extension]
public static class RouletteBetTypeBinarySerializer
{

	[Extension]
	public static bool TryReadRouletteBetType(IBinaryReadStream stream, out RouletteBetType value) { }

	[Extension]
	public static void WriteRouletteBetType(IBinaryWriteStream stream, RouletteBetType value) { }

}

