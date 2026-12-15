namespace Models.References.PlotContainers;

[Extension]
public static class PlotContainerSlotDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPlotContainerSlotDescription(IBinaryReadStream stream0, ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptionEnum, out PlotContainerSlotDescription value0) { }

	[Extension]
	public static void WritePlotContainerSlotDescription(IBinaryWriteStream stream0, PlotContainerSlotDescription value) { }

}

