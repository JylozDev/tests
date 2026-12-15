namespace Models.References.Surrender;

[Extension]
public static class SurrenderConfigBinarySerializer
{

	[Extension]
	public static bool TryReadSurrenderConfig(IBinaryReadStream stream0, out SurrenderConfig value0) { }

	[Extension]
	public static void WriteSurrenderConfig(IBinaryWriteStream stream0, SurrenderConfig value) { }

}

