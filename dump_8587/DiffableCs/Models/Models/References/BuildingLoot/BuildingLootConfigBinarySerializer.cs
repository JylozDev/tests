namespace Models.References.BuildingLoot;

[Extension]
public static class BuildingLootConfigBinarySerializer
{

	[Extension]
	public static bool TryReadBuildingLootConfig(IBinaryReadStream stream0, ReadOnlyEnum<BuilderLootDescription> BuilderLootDescriptionEnum, out BuildingLootConfig value0) { }

	[Extension]
	public static void WriteBuildingLootConfig(IBinaryWriteStream stream0, BuildingLootConfig value) { }

}

