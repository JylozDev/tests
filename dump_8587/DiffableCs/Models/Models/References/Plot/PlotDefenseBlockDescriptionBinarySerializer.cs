namespace Models.References.Plot;

[Extension]
public static class PlotDefenseBlockDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPlotDefenseBlockDescription(IBinaryReadStream stream0, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, out PlotDefenseBlockDescription value0) { }

	[Extension]
	public static void WritePlotDefenseBlockDescription(IBinaryWriteStream stream0, PlotDefenseBlockDescription value) { }

}

