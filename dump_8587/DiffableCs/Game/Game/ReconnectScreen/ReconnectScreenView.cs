namespace Game.ReconnectScreen;

public class ReconnectScreenView : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _description; //Field offset: 0x20
	[SerializeField]
	private ClickButtonView _reconnectView; //Field offset: 0x28
	private GameObject _gameObject; //Field offset: 0x30

	private GameObject CachedGameObject
	{
		private get { } //Length: 124
	}

	public ClickButtonView ReconnectButtonView
	{
		 get { } //Length: 5
	}

	public ReconnectScreenView() { }

	private GameObject get_CachedGameObject() { }

	public ClickButtonView get_ReconnectButtonView() { }

	public void SetActive(bool isActive) { }

	public void SetDescription(string text) { }

}

