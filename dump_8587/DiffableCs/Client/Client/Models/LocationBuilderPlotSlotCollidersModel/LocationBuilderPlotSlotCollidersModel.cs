namespace Client.Models.LocationBuilderPlotSlotCollidersModel;

public class LocationBuilderPlotSlotCollidersModel : ILocationBuilderPlotSlotCollidersModel
{
	private readonly Dictionary<OutbuildingSlotDescription, CollidersIdData> _outbuildingColliders; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollidersIdData <MainBuilding>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CollidersIdData <CompoundWall>k__BackingField; //Field offset: 0x20

	public override CollidersIdData CompoundWall
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CollidersIdData MainBuilding
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationBuilderPlotSlotCollidersModel(PlotSchemeDescription scheme) { }

	[CompilerGenerated]
	public override CollidersIdData get_CompoundWall() { }

	[CompilerGenerated]
	public override CollidersIdData get_MainBuilding() { }

	public override CollidersIdData OutBuilding(OutbuildingSlotDescription slot) { }

}

