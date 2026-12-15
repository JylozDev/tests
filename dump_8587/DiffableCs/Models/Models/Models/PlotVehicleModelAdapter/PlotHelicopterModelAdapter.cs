namespace Models.Models.PlotVehicleModelAdapter;

public class PlotHelicopterModelAdapter : IPlotVehicleModelAdapter<HelicopterDescription>
{

	public PlotHelicopterModelAdapter() { }

	public override Vector3 GetTrunkLocalPosition(HelicopterDescription vehicle) { }

	public override CollidersDescription GetVehicleGarageSlotColliders(HelicopterDescription vehicle) { }

	public override float GetVerticalDistanceFromPivotToGroundInRest(HelicopterDescription vehicle) { }

	public override bool HasTrunk(HelicopterDescription vehicle) { }

}

