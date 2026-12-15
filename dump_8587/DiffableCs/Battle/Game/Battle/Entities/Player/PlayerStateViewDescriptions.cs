namespace Game.Battle.Entities.Player;

[CreateAssetMenu(fileName = "PlayerStateViewDescriptions", menuName = "ScriptableObjects/ViewDescription/PlayerStateViewDescriptions")]
[DefaultMember("Item")]
public class PlayerStateViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<PlayerStateViewDescription> _playerStateViewDescriptions; //Field offset: 0x18
	private readonly Dictionary<BattleCharacterState, Switch> _switchByStateDict; //Field offset: 0x20

	public Switch Item
	{
		 get { } //Length: 81
	}

	public PlayerStateViewDescriptions() { }

	public Switch get_Item(BattleCharacterState battleCharacterState) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

