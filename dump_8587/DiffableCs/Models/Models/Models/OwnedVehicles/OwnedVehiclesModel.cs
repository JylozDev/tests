namespace Models.Models.OwnedVehicles;

public class OwnedVehiclesModel
{
	private readonly Dictionary<Int64, VehicleModel> _vehicles; //Field offset: 0x10

	public OwnedVehiclesModel() { }

	public void AddVehicle(VehicleModel vehicleModel) { }

	public void RemoveVehicle(VehicleModel vehicleModel) { }

	public bool TryGetVehicle(long publicId, out VehicleModel vehicleModel) { }

}

