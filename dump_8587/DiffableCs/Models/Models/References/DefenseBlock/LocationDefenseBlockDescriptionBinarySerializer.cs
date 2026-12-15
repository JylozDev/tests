namespace Models.References.DefenseBlock;

[Extension]
public static class LocationDefenseBlockDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLocationDefenseBlockDescription(IBinaryReadStream stream0, ReadOnlyEnum<DefenseBlockDescription> DefenseBlockDescriptionEnum, out LocationDefenseBlockDescription value0) { }

	[Extension]
	public static void WriteLocationDefenseBlockDescription(IBinaryWriteStream stream0, LocationDefenseBlockDescription value) { }

}

