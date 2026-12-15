namespace Models.References.Location.LocationTraders;

[Extension]
public static class NPCConfigBinarySerializer
{

	[Extension]
	public static bool TryReadNPCConfig(IBinaryReadStream stream0, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, out NPCConfig value0) { }

	[Extension]
	public static void WriteNPCConfig(IBinaryWriteStream stream0, NPCConfig value) { }

}

