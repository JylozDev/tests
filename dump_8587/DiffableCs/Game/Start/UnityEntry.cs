namespace Start;

public class UnityEntry : MonoBehaviour
{
	[SerializeField]
	private ViewContainer _viewContainer; //Field offset: 0x20
	private Game _game; //Field offset: 0x28

	public Game Game
	{
		 get { } //Length: 5
	}

	public Options Options
	{
		 get { } //Length: 30
	}

	public UnityEntry() { }

	private void ApplyDeepLinkConfig(string url) { }

	private void Awake() { }

	public Game get_Game() { }

	public Options get_Options() { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void Update() { }

}

