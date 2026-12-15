namespace Client.Models.LocationBuilderPlotsCollidersModel;

public class LocationBuilderPlotsCollidersModel : ILocationBuilderPlotsCollidersModel
{
	private readonly Dictionary<PlotSlotDescription, ILocationBuilderPlotSlotCollidersModel> _slotColliders; //Field offset: 0x10

	public LocationBuilderPlotsCollidersModel(PlotSchemeDescription scheme, IEnumerable<PlotSlotDescription> slots) { }

	public override ILocationBuilderPlotSlotCollidersModel GetPlotSlotColliders(PlotSlotDescription slot) { }

}

