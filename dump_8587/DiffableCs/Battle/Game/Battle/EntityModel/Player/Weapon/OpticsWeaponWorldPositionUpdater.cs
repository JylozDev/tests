namespace Game.Battle.EntityModel.Player.Weapon;

public class OpticsWeaponWorldPositionUpdater : IUpdater
{
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x10
	private readonly Transform _transform; //Field offset: 0x18
	private readonly WeaponDescription _weaponDescription; //Field offset: 0x20
	private readonly IMovementModel _movementModel; //Field offset: 0x28
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x30
	private readonly CinemachineAimingCameraFollow _aimingFollow; //Field offset: 0x38
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x40

	public OpticsWeaponWorldPositionUpdater(PlayerRotationInputModel rotationInputModel, Transform transform, WeaponDescription weaponDescription, IMovementModel movementModel, CharacterCrouchModel crouchModel, CinemachineAimingCameraFollow aimingCameraFollow, IPrimitiveModel<AimModeDescription> aimModeModel) { }

	public override void Update() { }

}

