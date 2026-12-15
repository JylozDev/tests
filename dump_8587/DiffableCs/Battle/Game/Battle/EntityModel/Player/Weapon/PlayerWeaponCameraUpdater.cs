namespace Game.Battle.EntityModel.Player.Weapon;

public class PlayerWeaponCameraUpdater : IUpdater
{
	private readonly CinemachineAimingCameraFollow _armedAimingCameraFollow; //Field offset: 0x10
	private readonly CinemachineVirtualCamera _armedCamera; //Field offset: 0x18
	private readonly IWeaponModel _weapon; //Field offset: 0x20
	private readonly AimStateModel _aimStateModel; //Field offset: 0x28
	private readonly WeaponViewDescriptions _viewDescriptions; //Field offset: 0x30
	private readonly CharacterCrouchModel _crouchModel; //Field offset: 0x38
	private readonly PlayerCameraModel _playerCameraModel; //Field offset: 0x40
	private readonly AimingModel _aiming; //Field offset: 0x48
	private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions; //Field offset: 0x50
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x58
	private readonly IPrimitiveModel<Boolean> _isLeftShoulderView; //Field offset: 0x60
	private WeaponDescription _oldWeapon; //Field offset: 0x68
	private readonly float _maxStep; //Field offset: 0x70
	private bool _isAimed; //Field offset: 0x74
	private bool _usesOptics; //Field offset: 0x75

	public PlayerWeaponCameraUpdater(CinemachineVirtualCamera armedCamera, IWeaponModel weapon, AimStateModel aimStateModel, WeaponViewDescriptions viewDescriptions, CharacterCrouchModel crouchModel, PlayerCameraModel playerCameraModel, AimingModel aiming, PlayerCameraViewDescriptions playerCameraViewDescriptions, IPrimitiveModel<AimModeDescription> aimModeModel, IPrimitiveModel<Boolean> isLeftShoulderView, float aimModeSwitchTime) { }

	private bool GetUsesOptics() { }

	private void SetupAimedCamera(WeaponDescription weapon) { }

	public override void Update() { }

}

