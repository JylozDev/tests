namespace Models.Models.PlotVehicleTransformModel;

public class PlotVehicleTransformModel : IPlotVehicleTransformModel
{
	private readonly DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> _descriptionModel; //Field offset: 0x0
	private readonly IPrimitiveData<TVehicleDescription> _vehicleData; //Field offset: 0x0
	private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter; //Field offset: 0x0

	public override Quaternion SlotOrientation
	{
		 get { } //Length: 42
	}

	public override Vector3 SlotPosition
	{
		 get { } //Length: 50
	}

	private TVehicleDescription Vehicle
	{
		private get { } //Length: 70
	}

	public PlotVehicleTransformModel`2(DescriptionModel<LocationVehicleSlotDescription`1<TPlotVehicleSlotDescription>> descriptionModel, IPrimitiveData<TVehicleDescription> vehicleData, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter) { }

	public override Quaternion get_SlotOrientation() { }

	public override Vector3 get_SlotPosition() { }

	private TVehicleDescription get_Vehicle() { }

	public override Vector3 GetVehiclePivotPosition() { }

	public override Vector3 GetVehicleTrunkPosition() { }

}

