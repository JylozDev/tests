namespace Models.References.Plot;

[Extension]
public static class PlotBuildingConfigBinarySerializer
{

	[Extension]
	public static bool TryReadPlotBuildingConfig(IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDescription> CompoundWallDescriptionEnum, ReadOnlyEnum<FirstAidCabinetDescription> FirstAidCabinetDescriptionEnum, ReadOnlyEnum<MainBuildingDescription> MainBuildingDescriptionEnum, out PlotBuildingConfig value0) { }

	[Extension]
	public static void WritePlotBuildingConfig(IBinaryWriteStream stream0, PlotBuildingConfig value) { }

}

