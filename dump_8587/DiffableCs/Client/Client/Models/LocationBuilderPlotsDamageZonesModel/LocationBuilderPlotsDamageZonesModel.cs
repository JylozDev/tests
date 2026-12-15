namespace Client.Models.LocationBuilderPlotsDamageZonesModel;

public class LocationBuilderPlotsDamageZonesModel : ILocationBuilderPlotsDamageZonesModel
{
	private readonly Dictionary<PlotSlotDescription, ILocationBuilderPlotSlotDamageZonesModel> _slotDamageZones; //Field offset: 0x10

	public LocationBuilderPlotsDamageZonesModel(IEnumerable<PlotSlotDescription> slots) { }

	public override ILocationBuilderPlotSlotDamageZonesModel GetPlotSlotDamageZones(PlotSlotDescription slot) { }

}

