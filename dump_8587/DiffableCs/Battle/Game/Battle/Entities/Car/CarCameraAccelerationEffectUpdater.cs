namespace Game.Battle.Entities.Car;

public class CarCameraAccelerationEffectUpdater : IUpdater
{
	private const float _weightGrowSpeed = 1,25; //Field offset: 0x0
	private readonly Cinemachine3rdPersonFollow _cameraFollow; //Field offset: 0x10
	private readonly CinemachineVirtualCamera _carCamera; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x20
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x28
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x30
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x38
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x40
	private readonly float _startDistance; //Field offset: 0x48
	private readonly float _minFov; //Field offset: 0x4C
	private readonly float _minHand; //Field offset: 0x50
	private readonly float _cameraOutOfCarDistanceDecreaseSpeed; //Field offset: 0x54
	private readonly float _cameraOutOfCarFovDecreaseSpeed; //Field offset: 0x58
	private readonly float _cameraOutOfCarHandDecreaseSpeed; //Field offset: 0x5C
	private readonly CarCameraView _carCameraView; //Field offset: 0x60

	public CarCameraAccelerationEffectUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable, CarCameraView carCameraView, PlayerEntityModel playerEntityModel) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0() { }

	public override void Update() { }

}

