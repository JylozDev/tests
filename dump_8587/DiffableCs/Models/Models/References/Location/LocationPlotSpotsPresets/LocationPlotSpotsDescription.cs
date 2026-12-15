namespace Models.References.Location.LocationPlotSpotsPresets;

[BinarySerializable]
public class LocationPlotSpotsDescription
{
	[CompilerGenerated]
	private readonly PlotSpotOrientedPoint[] <SpotsPoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32[]> <SpotsPointsIndexesPresets>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationPlotSpotsPreset> <Presets>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<LocationPlotSpotsPreset> Presets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotSpotOrientedPoint[] SpotsPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32[]> SpotsPointsIndexesPresets
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationPlotSpotsDescription(PlotSpotOrientedPoint[] spotsPoints, IReadOnlyList<Int32[]> spotsPointsIndexesPresets) { }

	[CompilerGenerated]
	public IReadOnlyList<LocationPlotSpotsPreset> get_Presets() { }

	[CompilerGenerated]
	public PlotSpotOrientedPoint[] get_SpotsPoints() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32[]> get_SpotsPointsIndexesPresets() { }

}

