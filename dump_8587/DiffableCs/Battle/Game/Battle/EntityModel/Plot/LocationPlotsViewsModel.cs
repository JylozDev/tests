namespace Game.Battle.EntityModel.Plot;

public class LocationPlotsViewsModel
{
	private readonly Dictionary<PlotSlotDescription, PlotView> _plots; //Field offset: 0x10
	private readonly Dictionary<PlotSlotDescription, PlotMainBuildingView> _mainBuildings; //Field offset: 0x18
	private readonly Dictionary<PlotSlotDescription, PlotCompoundWallView> _compoundWalls; //Field offset: 0x20
	private readonly Dictionary<ValueTuple`2<OutbuildingSlotDescription, PlotSlotDescription>, LocationPlotOutbuildingViewModel> _outbuildings; //Field offset: 0x28

	public LocationPlotsViewsModel() { }

	public void AddCompoundWall(PlotSlotDescription slotDescription, PlotCompoundWallView view) { }

	public void AddMainBuilding(PlotSlotDescription slotDescription, PlotMainBuildingView view) { }

	public void AddOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription, PlotOutbuildingView view) { }

	public void AddPlot(PlotSlotDescription slot, PlotView view) { }

	public void RemoveCompoundWall(PlotSlotDescription slotDescription) { }

	public void RemoveMainBuilding(PlotSlotDescription slotDescription) { }

	public void RemoveOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription) { }

	public void RemovePlot(PlotSlotDescription slot) { }

	public bool TryGetCompoundWall(PlotSlotDescription plotSlotDescription, out PlotCompoundWallView plotCompoundWallView) { }

	public bool TryGetMainBuilding(PlotSlotDescription plotSlotDescription, out PlotMainBuildingView view) { }

	public bool TryGetOutbuilding(OutbuildingSlotDescription slotDescription, PlotSlotDescription plotSlotDescription, out LocationPlotOutbuildingViewModel result) { }

	public bool TryGetPlot(PlotSlotDescription slot, out PlotView view) { }

}

