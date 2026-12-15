namespace Models.Utils.Extensions.Vehicles.Car;

public static class CarUpgradesHolderExtensions
{

	private static Vector3 GetCarHolderWorldPosition(in Vector3 holderLocalPosition, VehicleTransformModel transformModel) { }

	public static Vector3 GetCarHoodWorldPosition(CarModel carModel) { }

	public static Vector3 GetCarTrunkWorldPosition(CarModel carModel) { }

	public static Vector3 GetCarUndercarriageWorldPosition(CarModel carModel) { }

	private static Vector3 GetHolderWorldPosition(in Vector3 holderLocalPosition, in Vector3 carPivotPosition, in Quaternion carPivotOrientation) { }

	private static Vector3 GetPlotCarHolderWorldPosition(in Vector3 holderLocalPosition, IPlotVehicleTransformModel plotCarModel) { }

	public static Vector3 GetPlotCarHoodWorldPosition(IPlotCarModel plotCarModel) { }

	public static Vector3 GetPlotCarTrunkWorldPosition(IPlotCarModel plotCarModel) { }

	public static Vector3 GetPlotCarUndercarriageWorldPosition(IPlotCarModel plotCarModel) { }

}

