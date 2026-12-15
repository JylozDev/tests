namespace Models.References;

[Extension]
public static class SerializationConfigBinarySerializer
{

	[Extension]
	public static bool TryReadSerializationConfig(IBinaryReadStream stream0, out SerializationConfig value0) { }

	[Extension]
	public static void WriteSerializationConfig(IBinaryWriteStream stream0, SerializationConfig value) { }

}

