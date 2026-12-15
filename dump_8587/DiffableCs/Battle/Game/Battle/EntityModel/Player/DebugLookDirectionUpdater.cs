namespace Game.Battle.EntityModel.Player;

public class DebugLookDirectionUpdater : IUpdater
{
	private readonly ITransformModel _transformModel; //Field offset: 0x10
	private readonly LookDirectionModel _lookDirectionModel; //Field offset: 0x18
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _isLeftShoulderView; //Field offset: 0x28
	private readonly AimingModel _aimingModel; //Field offset: 0x30
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x38
	private readonly IWeaponModel _weaponModel; //Field offset: 0x40
	private readonly BattleCharacterConfig _config; //Field offset: 0x48
	private readonly DebugLookDirectionView _directionView; //Field offset: 0x50

	public DebugLookDirectionUpdater(ITransformModel transformModel, LookDirectionModel lookDirectionModel, GameObject parent, CharacterCrouchModel crouchModel, BattleCharacterConfig config, IPrimitiveModel<Boolean> isLeftShoulderView, AimingModel aimingModel, IPrimitiveModel<AimModeDescription> aimModeModel, IWeaponModel weaponModel) { }

	public override void Update() { }

}

