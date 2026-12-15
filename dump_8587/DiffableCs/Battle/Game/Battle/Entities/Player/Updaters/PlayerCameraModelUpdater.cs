namespace Game.Battle.Entities.Player.Updaters;

public class PlayerCameraModelUpdater : IUpdater
{
	private readonly IMovementModel _movementModel; //Field offset: 0x10
	private readonly CharacterAimingModel _aimingModel; //Field offset: 0x18
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x20
	private readonly BattleCharacterConfig _config; //Field offset: 0x28
	private readonly PlayerCameraModel _camera; //Field offset: 0x30
	private readonly IWeaponModel _weapon; //Field offset: 0x38
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x40
	private readonly PlayerCameraViewDescriptions _cameraViewDescription; //Field offset: 0x48
	private readonly IPrimitiveModel<Boolean> _isLeftShoulderView; //Field offset: 0x50
	private float _shoulderSwitchTime; //Field offset: 0x58
	private bool _isLeftShoulder; //Field offset: 0x5C

	public PlayerCameraModelUpdater(IMovementModel movementModel, CharacterAimingModel aimingModel, CharacterCrouchModel crouch, BattleCharacterConfig config, PlayerCameraModel camera, IWeaponModel weapon, IPrimitiveModel<AimModeDescription> aimModeModel, PlayerCameraViewDescriptions cameraViewDescription, IPrimitiveModel<Boolean> isLeftShoulderView) { }

	public override void Update() { }

	private void UpdateFollowPosition() { }

	private void UpdateShoulderSwitchProgress() { }

}

