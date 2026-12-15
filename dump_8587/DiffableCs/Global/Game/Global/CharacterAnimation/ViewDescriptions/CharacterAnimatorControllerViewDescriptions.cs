namespace Game.Global.CharacterAnimation.ViewDescriptions;

[CreateAssetMenu(fileName = "CharacterAnimatorControllerViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CharacterAnimatorControllerViewDescriptions")]
public class CharacterAnimatorControllerViewDescriptions : ScriptableObject
{
	[SerializeField]
	private AnimatorControllerReference[] _male; //Field offset: 0x18
	[SerializeField]
	private AnimatorControllerReference[] _female; //Field offset: 0x20

	public CharacterAnimatorControllerViewDescriptions() { }

	public RuntimeAnimatorController Get(CharacterSexDescription sex, BattleCharacterAnimatorLayerDescription layer) { }

	public IReadOnlyList<AnimatorControllerReference> Get(CharacterSexDescription sex) { }

}

