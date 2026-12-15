namespace Models.References.Plot;

[Extension]
public static class PlotDoorDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadPlotDoorDescription(IBinaryReadStream stream0, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, out PlotDoorDescription value0) { }

	[Extension]
	public static void WritePlotDoorDescription(IBinaryWriteStream stream0, PlotDoorDescription value) { }

}

