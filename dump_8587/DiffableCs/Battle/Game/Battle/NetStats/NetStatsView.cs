namespace Game.Battle.NetStats;

public class NetStatsView : MonoBehaviour
{
	[SerializeField]
	private GameObject _gameObject; //Field offset: 0x20
	[SerializeField]
	public TextMeshProUGUI Titles; //Field offset: 0x28
	[SerializeField]
	public TextMeshProUGUI Values; //Field offset: 0x30
	private Nullable<Boolean> _isEnabled; //Field offset: 0x38

	public NetStatsView() { }

	public void SetEnabled(bool value) { }

	private void Start() { }

}

