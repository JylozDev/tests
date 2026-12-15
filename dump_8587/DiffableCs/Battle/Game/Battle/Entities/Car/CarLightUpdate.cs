namespace Game.Battle.Entities.Car;

public class CarLightUpdate : LODUpdater
{
	private readonly CarHeadlightsView _view; //Field offset: 0x18
	private readonly VehicleSeatsModel _carSeatsModel; //Field offset: 0x20
	private readonly CarDriveInputModel _driveInput; //Field offset: 0x28
	private readonly float _breakLightSpeed; //Field offset: 0x30
	private bool _isBraking; //Field offset: 0x34
	private float _brakingProgress; //Field offset: 0x38

	private bool IsReverseGear
	{
		private get { } //Length: 27
	}

	public CarLightUpdate(CarHeadlightsView view, VehicleSeatsModel carSeatsModel, CarDriveInputModel driveInput, float breakLightSpeed) { }

	private bool get_IsReverseGear() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateBrakeLight() { }

}

