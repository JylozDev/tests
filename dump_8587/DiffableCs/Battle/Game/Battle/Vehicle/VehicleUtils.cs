namespace Game.Battle.Vehicle;

public static class VehicleUtils
{

	public static MapMarkerType GetVehicleMarkerType(VehicleTypeDescription vehicleTypeDescription, bool isPlayerVehicle) { }

	public static bool TryGetVehicleSimulatedPivotTransform(long simulatedTickIndex, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, Interpolation<T> interpolation, CastToPhysicsBodyData<T> castToPhysicsBodyData, VehicleTransformModel vehicleTransform, out Vector3 pivotPosition, out Quaternion pivotOrientation) { }

	private static bool TryGetVehicleSimulatedTimelineData(long simulatedTickIndex, TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, Interpolation<T> interpolation, out T simulatedData) { }

}

