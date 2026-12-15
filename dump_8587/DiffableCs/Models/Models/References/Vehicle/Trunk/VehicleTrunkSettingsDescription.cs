namespace Models.References.Vehicle.Trunk;

public static class VehicleTrunkSettingsDescription
{

	public static int GetVehicleEntityId(int vehicleTrunkEntityId) { }

	public static int GetVehicleTrunkCargoInventorySlotEntityId(VehicleTrunkModel trunkModel, CargoInventorySlotDescription slotDescription) { }

	public static int GetVehicleTrunkCargoInventorySlotEntityId(int trunkEntityId, CargoInventorySlotDescription slotDescription) { }

	public static int GetVehicleTrunkEntityId(int vehicleEntityId) { }

	public static Vector3 GetVehicleTrunkWorldPosition(in Vector3 trunkLocalPosition, in Vector3 vehiclePivotPosition, in Quaternion vehiclePivotOrientation) { }

}

