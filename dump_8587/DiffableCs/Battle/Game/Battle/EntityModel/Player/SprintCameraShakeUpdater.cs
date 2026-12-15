namespace Game.Battle.EntityModel.Player;

public class SprintCameraShakeUpdater : IUpdater
{
	private const float MinVelocityLen = 0,1; //Field offset: 0x0
	private const float NoiseChangeSpeed = 6; //Field offset: 0x0
	private const float FovChangeSpeed = 3,5; //Field offset: 0x0
	private readonly SprintModel _sprint; //Field offset: 0x10
	private readonly CinemachineVirtualCamera _sprintCamera; //Field offset: 0x18
	private readonly CharacterControllerModel _character; //Field offset: 0x20
	private readonly CinemachineBasicMultiChannelPerlin _perlin; //Field offset: 0x28
	private readonly PlayerRotationInputModel _rotationInput; //Field offset: 0x30
	private readonly CharacterVelocityModel _velocityModel; //Field offset: 0x38
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x40
	private bool _isSprinting; //Field offset: 0x48
	private float _amplitudeFactor; //Field offset: 0x4C
	private float _fovFactor; //Field offset: 0x50
	private readonly float _maxAmplitudeGain; //Field offset: 0x54
	private readonly float _maxFov; //Field offset: 0x58
	private readonly float _minFov; //Field offset: 0x5C

	public SprintCameraShakeUpdater(SprintModel sprint, CharacterControllerModel character, PlayerRotationInputModel rotationInput, CharacterVelocityModel velocityModel, IBattleCharacterStateModel stateModel, BattleScreenView battleScreenView) { }

	public override void Update() { }

}

