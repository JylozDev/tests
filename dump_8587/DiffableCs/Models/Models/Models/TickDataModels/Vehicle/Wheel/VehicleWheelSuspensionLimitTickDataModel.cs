namespace Models.Models.TickDataModels.Vehicle.Wheel;

public class VehicleWheelSuspensionLimitTickDataModel
{
	public float AllowedPenetration; //Field offset: 0x10
	public float ErrorCorrection; //Field offset: 0x14
	public float Restitution; //Field offset: 0x18
	public int SuspensionLimitConstraintId; //Field offset: 0x1C

	public VehicleWheelSuspensionLimitTickDataModel() { }

}

