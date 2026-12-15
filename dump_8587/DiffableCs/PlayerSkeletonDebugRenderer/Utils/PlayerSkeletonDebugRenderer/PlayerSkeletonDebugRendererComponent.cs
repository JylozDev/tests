namespace Utils.PlayerSkeletonDebugRenderer;

public class PlayerSkeletonDebugRendererComponent : MonoBehaviour
{
	public bool DrawSkeletons; //Field offset: 0x20
	private readonly IPlayerSkeletonDebugRenderer _playerSkeletonDebugRenderer; //Field offset: 0x28
	private Func<IEnumerable`1<BattleCharacterModel>> _getBattleCharacters; //Field offset: 0x30

	public PlayerSkeletonDebugRendererComponent() { }

	public void Init(Func<IEnumerable`1<BattleCharacterModel>> getBattleCharacters) { }

}

