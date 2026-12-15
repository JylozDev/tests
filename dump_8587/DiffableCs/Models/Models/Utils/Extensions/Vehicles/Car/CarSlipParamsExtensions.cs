namespace Models.Utils.Extensions.Vehicles.Car;

public static class CarSlipParamsExtensions
{

	public static ValueTuple<Single, Int32> CalculateSlipAngle(float wheelLinearVelocityZ, float wheelLinearVelocityX) { }

	public static ValueTuple<CarSlipRatioType, Single, Int32> CalculateSlipRatio(float wheelLinearVelocityZ, float wheelAngularLinearVelocityZ, float maxSlipRatio, bool isBlocked, bool isBurnoutInner, bool isBurnoutOuter) { }

}

