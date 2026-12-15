namespace Models.Models.BattleCharacterCamera;

public class BattleCharacterCameraModel
{
	private readonly BattleCharacterConfig _battleCharacterConfig; //Field offset: 0x10
	private readonly AimingModel _aimingModel; //Field offset: 0x18
	private readonly CrouchModel _crouchModel; //Field offset: 0x20
	private readonly IWeaponModel _weaponModel; //Field offset: 0x28
	private readonly BodyIdModel _bodyIdModel; //Field offset: 0x30
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x38
	private readonly IPrimitiveModel<Boolean> _isLeftShoulderView; //Field offset: 0x40

	private bool IsLeftShoulder
	{
		private get { } //Length: 115
	}

	public BattleCharacterCameraModel(BattleCharacterConfig battleCharacterConfig, AimingModel aimingModel, CrouchModel crouchModel, IWeaponModel weaponModel, BodyIdModel bodyIdModel, IPrimitiveModel<AimModeDescription> aimModeModel, IPrimitiveModel<Boolean> isLeftShoulderView) { }

	public Vector3 CalculateCameraPositionForInteract(in Vector3 battleCharacterTransformPosition, in Quaternion battleCharacterLookRotation, long now, SphereCastModel sphereCastModel, PhysicsData physicsData) { }

	public Vector3 CalculateCameraPositionForShot(in Vector3 battleCharacterShotTransformPosition, in Quaternion battleCharacterShotLookRotation, long now, SphereCastModel sphereCastModel, PhysicsData physicsData) { }

	public Vector3 CalculateCameraPositionForThreatNpc(in Vector3 battleCharacterTransformPosition, in Vector3 battleCharacterLookDirection, long now) { }

	private bool get_IsLeftShoulder() { }

}

