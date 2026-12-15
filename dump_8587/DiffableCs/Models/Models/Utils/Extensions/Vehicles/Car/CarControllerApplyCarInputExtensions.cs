namespace Models.Utils.Extensions.Vehicles.Car;

public static class CarControllerApplyCarInputExtensions
{

	public static void ClearCarMoveInput(CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput) { }

	public static void ClearCarSteeringInput(CarSteeringInputModel steeringInput) { }

	public static CarMoveInputDescription ConvertDriverInputToCarMoveInput(float zDriverInput, bool burnoutDriverInput, bool isEngineSpeedEnoughForHandling) { }

	public static ValueTuple<Boolean, Boolean> ConvertDriverInputToCarSteeringInput(float xDriverInput, bool isForceSteering, bool isForceSteeringToLeft) { }

	public static CarMoveInputDescription ConvertParkingInputToCarMoveInput(bool isBrakeForward, bool isBrakeBackward) { }

	public static void SetCarInputByDriverInputFromData(CarMoveInputDescription carMoveInputValue, bool handBrakeDriverInput, CarDescription carDescription, float linearVelocityAlongZ, CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput) { }

}

