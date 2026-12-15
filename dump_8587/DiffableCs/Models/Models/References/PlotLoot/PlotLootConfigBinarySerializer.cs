namespace Models.References.PlotLoot;

[Extension]
public static class PlotLootConfigBinarySerializer
{

	[Extension]
	public static bool TryReadPlotLootConfig(IBinaryReadStream stream0, ReadOnlyEnum<BuilderLootDescription> BuilderLootDescriptionEnum, out PlotLootConfig value0) { }

	[Extension]
	public static void WritePlotLootConfig(IBinaryWriteStream stream0, PlotLootConfig value) { }

}

