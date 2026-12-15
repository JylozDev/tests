namespace Game.Battle.Entities.Player.Camera;

public class CameraAnimationUpdater : IUpdater
{
	private readonly CinemachineVirtualCamera _armedCamera; //Field offset: 0x10
	private readonly CinemachineAimingCameraFollow _aimingCameraFollow; //Field offset: 0x18
	private readonly CinemachineCameraOffset _armedCameraOffset; //Field offset: 0x20
	private readonly AnimationIKView _animationView; //Field offset: 0x28
	private readonly CharacterFireModel _fireModel; //Field offset: 0x30
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x38
	private float _deltaFovArmed; //Field offset: 0x40
	private float _deltaFovAimed; //Field offset: 0x44
	private float _deltaDutchArmed; //Field offset: 0x48
	private float _cachedFovArmed; //Field offset: 0x4C
	private float _cachedFovAimed; //Field offset: 0x50
	private float _cachedDutchArmed; //Field offset: 0x54
	private float _shotFovTarget; //Field offset: 0x58
	private float _shotFovCurrent; //Field offset: 0x5C
	private float _shotFovVelocity; //Field offset: 0x60
	private float _shotFovAttackTime; //Field offset: 0x64
	private float _shotFovAttackEndTs; //Field offset: 0x68
	private float _shotFovDecayTime; //Field offset: 0x6C
	private float _rollKickTarget; //Field offset: 0x70
	private float _rollKickCurrent; //Field offset: 0x74
	private float _rollKickVelocity; //Field offset: 0x78
	private float _rollKickAttackTime; //Field offset: 0x7C
	private float _rollKickAttackEndTs; //Field offset: 0x80
	private float _rollKickDecayTime; //Field offset: 0x84

	public CameraAnimationUpdater(CinemachineVirtualCamera armedCamera, AnimationIKView animationView, CharacterFireModel fireModel, SelectedWeaponModel selectedWeaponModel) { }

	private void ResolveFovAttack(WeaponShotCameraViewDescription description) { }

	private void ResolveRollKick(WeaponShotCameraViewDescription description) { }

	private void ResolveShotAnimations() { }

	private void RollbackDutch(float delta, float cachedValue, CinemachineVirtualCamera camera) { }

	private void RollbackFov(float delta, float cachedValue, CinemachineVirtualCamera camera) { }

	private void RollbackFov(float delta, float cachedValue, CinemachineAimingCameraFollow camera) { }

	public override void Update() { }

	private void UpdateFovAttack() { }

	private void UpdateFovDecay() { }

	private void UpdateRollAttack() { }

	private void UpdateRollDecay() { }

}

