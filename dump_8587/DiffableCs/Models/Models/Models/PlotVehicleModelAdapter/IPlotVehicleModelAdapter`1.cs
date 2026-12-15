namespace Models.Models.PlotVehicleModelAdapter;

public interface IPlotVehicleModelAdapter
{

	public Vector3 GetTrunkLocalPosition(T vehicle) { }

	public CollidersDescription GetVehicleGarageSlotColliders(T vehicle) { }

	public float GetVerticalDistanceFromPivotToGroundInRest(T vehicle) { }

	public bool HasTrunk(T vehicle) { }

}

