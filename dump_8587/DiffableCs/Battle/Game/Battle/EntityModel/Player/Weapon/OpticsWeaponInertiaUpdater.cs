namespace Game.Battle.EntityModel.Player.Weapon;

public class OpticsWeaponInertiaUpdater : IUpdater
{
	private readonly CharacterWeaponView _view; //Field offset: 0x10
	private readonly WeaponInertiaData _inertiaData; //Field offset: 0x18
	private readonly PlayerRotationInputModel _rotation; //Field offset: 0x20
	private readonly CharacterRelativeVelocityModel _relativeVelocity; //Field offset: 0x28
	private readonly IMovementModel _movementModel; //Field offset: 0x30
	private Vector2 _oldRotation; //Field offset: 0x38
	private Quaternion _inertia; //Field offset: 0x40
	private float _oldPositionY; //Field offset: 0x50
	private Vector3 _weaponRotation; //Field offset: 0x54
	private Quaternion _weaponQuaternion; //Field offset: 0x60
	private readonly WeaponViewData _weaponViewData; //Field offset: 0x70

	public OpticsWeaponInertiaUpdater(CharacterWeaponView view, WeaponInertiaData inertiaData, PlayerRotationInputModel rotation, CharacterRelativeVelocityModel relativeVelocity, IMovementModel movementModel, AimModeDescription aimMode) { }

	public override void Update() { }

}

