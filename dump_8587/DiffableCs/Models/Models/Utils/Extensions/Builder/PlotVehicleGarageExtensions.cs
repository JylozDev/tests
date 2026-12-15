namespace Models.Utils.Extensions.Builder;

public static class PlotVehicleGarageExtensions
{

	public static bool AreAllVehicleGaragesEmpty(PlotModel plotModel, VehicleTypeDescription vehicleType) { }

	private static bool AreAllVehicleGaragesEmpty(IEnumerable<IPlotVehicleModel> plotVehicles) { }

	public static ValueTuple<OrientedPoint, Single> GetRentCarSpawnPointAndDirtyLevel(PlotCarGarageModel carGarageModel) { }

	public static bool TryGetPlotFirstEmptyVehicleSlot(PlotModel plotModel, VehicleTypeDescription vehicleType, out Vector3 spawnPosition, out Quaternion spawnOrientation, out float dirtyLevel) { }

	private static bool TryGetPlotFirstEmptyVehicleSlot(IEnumerable<IPlotVehicleModel`2<TPlotVehicleSlotDescription, TVehicleDescription>> plotVehicles, out Vector3 spawnPosition, out Quaternion spawnOrientation, out float dirtyLevel) { }

}

