namespace Models.References.Helicopter.Settings;

[Extension]
public static class HelicopterConfigBinarySerializer
{

	[Extension]
	public static bool TryReadHelicopterConfig(IBinaryReadStream stream0, out HelicopterConfig value0) { }

	[Extension]
	public static void WriteHelicopterConfig(IBinaryWriteStream stream0, HelicopterConfig value) { }

}

