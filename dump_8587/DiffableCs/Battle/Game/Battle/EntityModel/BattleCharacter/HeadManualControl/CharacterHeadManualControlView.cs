namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class CharacterHeadManualControlView : MonoBehaviour
{
	[SerializeField]
	private Transform _neck; //Field offset: 0x20
	[SerializeField]
	private Transform _head; //Field offset: 0x28
	[SerializeField]
	private Transform _spineTopBone; //Field offset: 0x30
	[SerializeField]
	private Vector3 _spineTopForward; //Field offset: 0x38
	private ICharacterHeadManualControlRule _neckControlRule; //Field offset: 0x48
	private ICharacterHeadManualControlRule _headControlRule; //Field offset: 0x50
	private Quaternion _spineForwardOffset; //Field offset: 0x58
	private Quaternion _lookRotation; //Field offset: 0x68
	private float _deformationWeight; //Field offset: 0x78

	public CharacterHeadManualControlView() { }

	private void Awake() { }

	public void ManualUpdate() { }

	private void OnValidate() { }

	public void SetDeformationWeight(float deformationWeight) { }

	public void SetLookRotation(in Quaternion lookRotation) { }

	public void SetRules(ICharacterHeadManualControlRule neckControlRule, ICharacterHeadManualControlRule headControlRule) { }

}

