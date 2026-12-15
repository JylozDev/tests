namespace Game.Battle.Entities.Player.Updaters;

public class PlayerAimingCameraWeightUpdater : IUpdater
{
	private const float _dampingResetSpeed = 1; //Field offset: 0x0
	private readonly CinemachineAimingCameraFollow _aimingCameraFollow; //Field offset: 0x10
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x18
	private readonly AimStateModel _aimState; //Field offset: 0x20
	private readonly float _maxStep; //Field offset: 0x28
	private readonly float _defaultIntoDamping; //Field offset: 0x2C
	private float _enteringBeginWeight; //Field offset: 0x30
	private AimStateDescription _oldState; //Field offset: 0x38

	public PlayerAimingCameraWeightUpdater(CinemachineAimingCameraFollow aimingCameraFollow, CharacterAimingModel aimingModel, AimStateModel aimState, float minimalAimingOutTime) { }

	public override void Update() { }

}

