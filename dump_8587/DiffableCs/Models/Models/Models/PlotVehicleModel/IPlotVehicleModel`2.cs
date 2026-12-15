namespace Models.Models.PlotVehicleModel;

public interface IPlotVehicleModel : IPlotVehicleModel
{

	public LocationVehicleSlotDescription<TPlotVehicleSlotDescription> Description
	{
		 get { } //Length: 0
	}

	public DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> DescriptionModel
	{
		 get { } //Length: 0
	}

	public TVehicleDescription VehicleDescription
	{
		 get { } //Length: 0
	}

	public LocationVehicleSlotDescription<TPlotVehicleSlotDescription> get_Description() { }

	public DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> get_DescriptionModel() { }

	public TVehicleDescription get_VehicleDescription() { }

	public void SetVehicle(TVehicleDescription vehicleDescription) { }

}

