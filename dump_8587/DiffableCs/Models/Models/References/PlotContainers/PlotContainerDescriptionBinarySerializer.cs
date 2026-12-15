namespace Models.References.PlotContainers;

[Extension]
public static class PlotContainerDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPlotContainerDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, out PlotContainerDescription value0) { }

	[Extension]
	public static void WritePlotContainerDescription(IBinaryWriteStream stream0, PlotContainerDescription value) { }

}

