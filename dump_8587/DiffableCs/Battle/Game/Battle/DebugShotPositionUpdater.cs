namespace Game.Battle;

public class DebugShotPositionUpdater : IUpdater
{
	private readonly DebugShotPositionView _view; //Field offset: 0x10
	private readonly IWeaponModel _weapon; //Field offset: 0x18
	private readonly PlayerRotationInputModel _rotationInputModel; //Field offset: 0x20
	private readonly SetMovementModel _movementModel; //Field offset: 0x28
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x30
	private readonly HealthModel _healthModel; //Field offset: 0x38
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x40

	public DebugShotPositionUpdater(DebugShotPositionView view, IWeaponModel weapon, PlayerRotationInputModel rotationInputModel, SetMovementModel movementModel, CharacterCrouchModel crouchModel, HealthModel healthModel, IPrimitiveModel<AimModeDescription> aimModeModel) { }

	public override void Update() { }

}

