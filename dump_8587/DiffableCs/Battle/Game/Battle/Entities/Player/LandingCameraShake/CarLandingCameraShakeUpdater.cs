namespace Game.Battle.Entities.Player.LandingCameraShake;

public class CarLandingCameraShakeUpdater : IUpdater
{
	private const float _minGain = 0; //Field offset: 0x0
	private readonly CarLandingCameraShakeModel _carLandingCameraShakeModel; //Field offset: 0x10
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x18
	private readonly CinemachineBasicMultiChannelPerlin _perlin; //Field offset: 0x20
	private readonly CinemachineVirtualCamera _carCamera; //Field offset: 0x28
	private readonly Cinemachine3rdPersonFollow _carCameraFollow; //Field offset: 0x30
	private readonly float _fieldOfView; //Field offset: 0x38
	private readonly float _cameraDistance; //Field offset: 0x3C
	private readonly float _verticalArmLength; //Field offset: 0x40
	private bool _isCameraShaking; //Field offset: 0x44
	private float _endTs; //Field offset: 0x48

	public CarLandingCameraShakeUpdater(CarLandingCameraShakeModel carLandingCameraShakeModel, BattleScreenView battleScreenView, PlayerCameraViewDescriptions playerCameraViewDescriptions, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__11_0() { }

	public override void Update() { }

	private void UpdateCamera() { }

}

