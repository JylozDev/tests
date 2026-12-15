namespace Game.Battle.EntityModel.Car;

public class CarEngineModelUpdater : IUpdater
{
	private readonly CarModel _car; //Field offset: 0x10
	private readonly CarViewDescriptions _viewDescriptions; //Field offset: 0x18
	private readonly CarViewDescription _carViewDescription; //Field offset: 0x20
	private readonly CarClientModel _carClientModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly VehicleSeatsModel _carSeatsModel; //Field offset: 0x38
	private int _gearIndex; //Field offset: 0x40
	private bool _isHandBreakUsed; //Field offset: 0x44
	private long _ts; //Field offset: 0x48
	private long _cutoffTs; //Field offset: 0x50
	private bool _isGearShiftInProcess; //Field offset: 0x58
	private int _currentGear; //Field offset: 0x5C
	private bool _hasDriver; //Field offset: 0x60
	private long _turnOffStartTs; //Field offset: 0x68
	private long _turnOffEndTs; //Field offset: 0x70
	private int _turnOffRpm; //Field offset: 0x78
	private float _lastTimePastFromMaxSpeed; //Field offset: 0x7C
	private float _lastWheelRpm; //Field offset: 0x80

	public CarEngineModelUpdater(CarModel car, CarViewDescriptions viewDescriptions, CarClientModel carClientModel, INow now) { }

	private int GetAdditiveRpmForMaxVelocity(float timePastFromMaxSpeed, int rpm) { }

	private int GetRpmWithCutoff(int rpm) { }

	private bool IsTurnOffInProcess() { }

	private void StartTurnOff() { }

	private void StopTurnOff() { }

	private int TurnOffFakeRpm() { }

	public override void Update() { }

	private void UpdateTimePastFromMaxSpeed(float speed) { }

}

