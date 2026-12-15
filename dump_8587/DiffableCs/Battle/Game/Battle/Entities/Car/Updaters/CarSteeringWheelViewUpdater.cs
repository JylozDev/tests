namespace Game.Battle.Entities.Car.Updaters;

public class CarSteeringWheelViewUpdater : LODUpdater
{
	private readonly CarSteeringModel _carSteering; //Field offset: 0x18
	private readonly VehicleAnimationView _vehicleAnimationView; //Field offset: 0x20
	private readonly CarSteeringSettingsModel _steeringSettings; //Field offset: 0x28
	private float _t; //Field offset: 0x30

	public CarSteeringWheelViewUpdater(CarSteeringModel carSteering, VehicleAnimationView vehicleAnimationView, CarSteeringSettingsModel steeringSettings) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

