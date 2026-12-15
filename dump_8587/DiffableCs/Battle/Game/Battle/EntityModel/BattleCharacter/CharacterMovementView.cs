namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterMovementView : MonoBehaviour
{
	[SerializeField]
	private Transform _transform; //Field offset: 0x20

	public CharacterMovementView() { }

	public Quaternion GetRotation() { }

	public void SetPosition(Vector3 position) { }

	public void SetRotation(float y, float z = 0) { }

	public void SetRotationXYZ(float x, float y, float z) { }

}

