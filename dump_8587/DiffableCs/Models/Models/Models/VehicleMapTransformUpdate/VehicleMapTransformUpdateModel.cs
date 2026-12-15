namespace Models.Models.VehicleMapTransformUpdate;

public class VehicleMapTransformUpdateModel
{
	private readonly LocationBoundsModel _locationBoundsModel; //Field offset: 0x10

	public VehicleMapTransformUpdateModel(LocationBoundsModel locationBoundsModel) { }

	public void CalculateVehicleMapTransformParams(VehicleTransformModel vehicleTransformModel, out int x, out int z) { }

	public void UpdateVehicleMapTransform(VehicleTransformModel vehicleTransformModel, VehicleMapTransformModel vehicleMapTransformModel) { }

}

