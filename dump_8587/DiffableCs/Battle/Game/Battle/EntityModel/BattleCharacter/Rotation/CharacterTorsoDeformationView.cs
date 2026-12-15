namespace Game.Battle.EntityModel.BattleCharacter.Rotation;

public class CharacterTorsoDeformationView : MonoBehaviour
{
	[SerializeField]
	private Transform _root; //Field offset: 0x20
	[SerializeField]
	private Transform _spine2; //Field offset: 0x28
	[SerializeField]
	private Transform _spine3; //Field offset: 0x30
	private Quaternion _deformation2; //Field offset: 0x38
	private Quaternion _deformation3; //Field offset: 0x48

	public CharacterTorsoDeformationView() { }

	private void ApplySpineDeformations() { }

	public void ManualUpdate() { }

	public void SetSpineDeformations(Quaternion deformation2, Quaternion deformation3) { }

}

