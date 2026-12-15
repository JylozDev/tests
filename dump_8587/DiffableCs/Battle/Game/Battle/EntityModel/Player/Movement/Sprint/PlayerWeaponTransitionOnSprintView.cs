namespace Game.Battle.EntityModel.Player.Movement.Sprint;

public class PlayerWeaponTransitionOnSprintView : MonoBehaviour
{
	private static readonly int _hash; //Field offset: 0x0
	private static readonly int _sprintLayer; //Field offset: 0x4
	[SerializeField]
	private Transform _rightArmParent; //Field offset: 0x20
	[SerializeField]
	private Transform _weaponParent; //Field offset: 0x28
	[SerializeField]
	private Transform _weapon; //Field offset: 0x30
	[SerializeField]
	private Animator _animator; //Field offset: 0x38
	private bool _isSprinting; //Field offset: 0x40

	private static PlayerWeaponTransitionOnSprintView() { }

	public PlayerWeaponTransitionOnSprintView() { }

	private void SetSprint(bool isSprint) { }

	private void Update() { }

}

