namespace Models.Models.PlotVehicleTransformModel;

public interface IPlotVehicleTransformModel
{

	public Quaternion SlotOrientation
	{
		 get { } //Length: 0
	}

	public Vector3 SlotPosition
	{
		 get { } //Length: 0
	}

	public Quaternion get_SlotOrientation() { }

	public Vector3 get_SlotPosition() { }

	public Vector3 GetVehiclePivotPosition() { }

	public Vector3 GetVehicleTrunkPosition() { }

}

