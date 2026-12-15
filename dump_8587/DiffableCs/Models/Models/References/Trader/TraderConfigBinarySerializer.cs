namespace Models.References.Trader;

[Extension]
public static class TraderConfigBinarySerializer
{

	[Extension]
	public static bool TryReadTraderConfig(IBinaryReadStream stream0, out TraderConfig value0) { }

	[Extension]
	public static void WriteTraderConfig(IBinaryWriteStream stream0, TraderConfig value) { }

}

