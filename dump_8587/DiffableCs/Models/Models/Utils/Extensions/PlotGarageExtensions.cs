namespace Models.Utils.Extensions;

public static class PlotGarageExtensions
{

	public static GarageEntityIds<TPlotVehicleSlotDescription> BuildEntityIds(IEntityIdGenerator entityIdGenerator, ReadOnlyEnum<TPlotVehicleSlotDescription> slotDescriptions) { }

	public static LocationGarageDescription<TPlotVehicleSlotDescription> BuildLocationDescription(PlotGarageDescription<TPlotVehicleSlotDescription> plotGarageDescription, GarageEntityIds<TPlotVehicleSlotDescription> entityIds, Vector3 worldPosition, Quaternion worldOrientation) { }

	private static Dictionary<TPlotVehicleSlotDescription, LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> BuildLocationVehicleSlots(IReadOnlyDictionary<TPlotVehicleSlotDescription, PlotGarageSlotDescription> plotVehicleSlotDescriptions, IReadOnlyDictionary<TPlotVehicleSlotDescription, Int32> slotIds, Vector3 worldPosition, Quaternion worldOrientation) { }

}

