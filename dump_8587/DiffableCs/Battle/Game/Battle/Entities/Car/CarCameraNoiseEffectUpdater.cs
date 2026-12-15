namespace Game.Battle.Entities.Car;

public class CarCameraNoiseEffectUpdater : IUpdater
{
	private const float _weightGrowSpeed = 1,25; //Field offset: 0x0
	private readonly CinemachineBasicMultiChannelPerlin _cameraMultiChannelPerlin; //Field offset: 0x10
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x18
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x20
	private readonly VehiclesClientModel _vehiclesModel; //Field offset: 0x28
	private readonly CarViewDescriptions _carViewDescriptions; //Field offset: 0x30
	private readonly PlayerCameraTypeModel _playerCameraTypeModel; //Field offset: 0x38
	private readonly GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x40
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x48
	private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel; //Field offset: 0x50
	private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel; //Field offset: 0x58
	private readonly PlayerClientModel _playerClientModel; //Field offset: 0x60
	private readonly float _cameraOutOfNoiseAmplitudeGain; //Field offset: 0x68
	private readonly float _cameraOutOfNoiseFrequencyGain; //Field offset: 0x6C
	private readonly float _minNoiseAmplitudeGain; //Field offset: 0x70
	private readonly float _minNoiseFrequencyGain; //Field offset: 0x74
	private float _speed; //Field offset: 0x78
	private readonly NoiseSettings _defaultNoise; //Field offset: 0x80
	private readonly NoiseSettings _explosionNoise; //Field offset: 0x88
	private readonly NoiseSettings _landingNoise; //Field offset: 0x90

	public CarCameraNoiseEffectUpdater(IBattleCharacterStateModel stateModel, InVehicleModel inVehicleModel, VehiclesClientModel vehiclesModel, CarViewDescriptions carViewDescriptions, IRegisterDisposable registerDisposable, PlayerCameraTypeModel playerCameraTypeModel, GrenadeViewDescriptions grenadeViewDescriptions, PlayerCameraViewDescriptions playerCameraViewDescriptions, GrenadeCameraShakingModel grenadeCameraShakingModel, CarCameraView carCameraView, CarLandingCameraShakeModel carLandingCameraShakeModel, PlayerClientModel playerClientModel) { }

	[CompilerGenerated]
	private void <.ctor>b__20_0() { }

	private void TakeCameraPerlin(out float amplitudeGain, out float frequencyGain, out NoiseSettings noiseSettings) { }

	public override void Update() { }

}

