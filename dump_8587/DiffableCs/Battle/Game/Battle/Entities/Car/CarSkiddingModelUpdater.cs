namespace Game.Battle.Entities.Car;

public class CarSkiddingModelUpdater : LODUpdater
{
	private const float SlipAngleSkiddingExitOffset = 2; //Field offset: 0x0
	private const float SlipThreshold = -0,1; //Field offset: 0x0
	private const float SkiddingByAxleVelocitiesThreshold = 2,5; //Field offset: 0x0
	private readonly CarWheelsModel _carWheelsModel; //Field offset: 0x18
	private readonly VehicleSuspensionSettingsModel _suspensionSettings; //Field offset: 0x20
	private readonly CarTireFrictionSettingsModel _tireFrictionSettings; //Field offset: 0x28
	private readonly CarClientModel _clientModel; //Field offset: 0x30
	private readonly float _slipAngleThreshold; //Field offset: 0x38
	private readonly float _skidVelocityThresholdSqr; //Field offset: 0x3C
	private readonly float _dustVelocityThresholdSqr; //Field offset: 0x40
	private readonly SurfaceTypeViewDescriptions _surfaceViewDescriptions; //Field offset: 0x48

	public CarSkiddingModelUpdater(CarWheelsModel carWheelsModel, VehicleSuspensionSettingsModel suspensionSettings, CarTireFrictionSettingsModel tireFrictionSettings, CarClientModel clientModel, float slipAngleThreshold, float skidVelocityThreshold, SurfaceTypeViewDescriptions surfaceViewDescriptions) { }

	private bool GetIsSlipAngleSkidding(float slipAngle, CarWheelSkiddingModel carWheelSkiddingModel) { }

	private bool GetIsSlipRatioSkidding(float slipRatio) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsWheelSkiddingByAxleSpin(CarAxleClientModel axleClientModel, VehiclePhysicsDataModel physicsDataModel, float wheelRadius, bool isLeft) { }

}

