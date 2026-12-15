namespace Models.Utils.Extensions.Builder;

public static class BuilderKinematicObjectsControllerIndexExtensions
{

	public static OrientedPoint GetBuildingPoint(LocationPlotSpotsModel locationPlotSpotsModel, int spotIndex, int globalIndex) { }

	private static OrientedPoint GetBuildingPoint(PlotSpotOrientedPoint spot, PlotConstructionSlotDescription slotDescription) { }

	public static int GetCompoundWallStartKinematicObjectsControllerIndex() { }

	public static int GetMainBuildingStartKinematicObjectsControllerIndex() { }

	public static int GetOutbuildingStartKinematicObjectsControllerIndex(OutbuildingSlotDescription slotDescription) { }

	public static bool TryGetCompoundWallIndex(int globalIndex, out int index) { }

	private static bool TryGetCompoundWallKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, int index, out KinematicObjectsControllerDescription description) { }

	public static bool TryGetDefensePanelModelByKinematicObjectIndex(PlotModel plotModel, int globalIndex, out DefenseBlockPublicModel defenseBlockPublicModel) { }

	public static bool TryGetKinematicObjectsController(ISettlementPlotBaseModel settlementPlotBaseModel, int globalIndex, out KinematicObjectsControllerDescription description) { }

	public static bool TryGetMainBuildingIndex(int globalIndex, out int index) { }

	private static bool TryGetMainBuildingKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, int index, out KinematicObjectsControllerDescription description) { }

	private static bool TryGetOutbuildingKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, OutbuildingSlotDescription outbuildingSlotDescription, int index, out KinematicObjectsControllerDescription description) { }

	public static bool TryGetOutbuildingSlotAndIndex(int globalIndex, out OutbuildingSlotDescription slot, out int index) { }

}

