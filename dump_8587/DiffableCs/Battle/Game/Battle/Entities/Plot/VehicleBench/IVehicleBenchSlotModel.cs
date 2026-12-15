namespace Game.Battle.Entities.Plot.VehicleBench;

public interface IVehicleBenchSlotModel : IItemSlotModel
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public IPlotVehicleModel PlotVehicleModel
	{
		 get { } //Length: 0
	}

	public IItemMoveContext CreateMoveContext() { }

	public bool get_IsEmpty() { }

	public IPlotVehicleModel get_PlotVehicleModel() { }

}

