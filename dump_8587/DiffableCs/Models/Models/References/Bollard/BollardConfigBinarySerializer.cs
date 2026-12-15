namespace Models.References.Bollard;

[Extension]
public static class BollardConfigBinarySerializer
{

	[Extension]
	public static bool TryReadBollardConfig(IBinaryReadStream stream0, out BollardConfig value0) { }

	[Extension]
	public static void WriteBollardConfig(IBinaryWriteStream stream0, BollardConfig value) { }

}

