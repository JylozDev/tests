namespace Game.Battle.EntityModel.Player.Weapon;

public class PlayerWeaponCollimatorView : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer _collimator; //Field offset: 0x20
	[Range(0, 3)]
	[SerializeField]
	private float _frestnelFromWeight; //Field offset: 0x28
	[Range(0, 3)]
	[SerializeField]
	private float _frestnelToWeight; //Field offset: 0x2C
	private MaterialPropertyBlock _propertyBlock; //Field offset: 0x30

	public PlayerWeaponCollimatorView() { }

	private void Awake() { }

	public void SetAim(float aim) { }

}

