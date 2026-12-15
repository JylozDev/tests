namespace Game.Battle.Entities.Car;

public class CarCameraAccelerationWeightSpeedUpdater : IUpdater
{
	private const float _weightGrowSpeed = 1,25; //Field offset: 0x0
	private const float _resultShift = 0,2; //Field offset: 0x0
	private const float _dotMultiplier = 0,35; //Field offset: 0x0
	private const float _dotShift = 0,6; //Field offset: 0x0
	private readonly Cinemachine3rdPersonFollow _cameraFollow; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x20
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x28
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x30
	private readonly PlayerClientModel _playerClientModel; //Field offset: 0x38
	private readonly CarCameraView _carCameraView; //Field offset: 0x40
	private float _speed; //Field offset: 0x48
	private float _weight; //Field offset: 0x4C

	public CarCameraAccelerationWeightSpeedUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, CarCameraView carCameraView, PlayerClientModel playerClientModel) { }

	public override void Update() { }

}

