namespace Models.References.Building;

[Extension]
public static class BuildingConfigBinarySerializer
{

	[Extension]
	public static bool TryReadBuildingConfig(IBinaryReadStream stream0, out BuildingConfig value0) { }

	[Extension]
	public static void WriteBuildingConfig(IBinaryWriteStream stream0, BuildingConfig value) { }

}

