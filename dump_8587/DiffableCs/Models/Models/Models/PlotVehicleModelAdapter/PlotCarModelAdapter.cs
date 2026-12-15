namespace Models.Models.PlotVehicleModelAdapter;

public class PlotCarModelAdapter : IPlotVehicleModelAdapter<CarDescription>
{

	public PlotCarModelAdapter() { }

	public override Vector3 GetTrunkLocalPosition(CarDescription vehicle) { }

	public override CollidersDescription GetVehicleGarageSlotColliders(CarDescription vehicle) { }

	public override float GetVerticalDistanceFromPivotToGroundInRest(CarDescription vehicle) { }

	public override bool HasTrunk(CarDescription vehicle) { }

}

