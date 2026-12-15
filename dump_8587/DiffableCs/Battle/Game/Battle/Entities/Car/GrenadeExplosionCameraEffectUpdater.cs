namespace Game.Battle.Entities.Car;

public class GrenadeExplosionCameraEffectUpdater : IUpdater
{
	private readonly CinemachineBasicMultiChannelPerlin _cameraMultiChannelPerlin; //Field offset: 0x10
	private readonly PlayerCameraTypeModel _playerCameraTypeModel; //Field offset: 0x18
	private readonly GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x20
	private readonly GrenadeCameraShakingModel _grenadeCameraShakingModel; //Field offset: 0x28
	private readonly float _defaultNoiseAmplitudeGain; //Field offset: 0x30
	private readonly float _defaultNoiseFrequencyGain; //Field offset: 0x34
	private readonly NoiseSettings _defaultNoise; //Field offset: 0x38
	private readonly NoiseSettings _explosionNoise; //Field offset: 0x40
	private readonly CameraType _cameraType; //Field offset: 0x48

	public GrenadeExplosionCameraEffectUpdater(IRegisterDisposable registerDisposable, PlayerCameraTypeModel playerCameraTypeModel, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeCameraShakingModel grenadeCameraShakingModel, CinemachineVirtualCamera camera, CameraType cameraType) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private void TakeCameraPerlin(out float amplitudeGain, out float frequencyGain, out NoiseSettings noiseSettings) { }

	public override void Update() { }

}

