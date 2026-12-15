namespace Game.Global.UI.Quests;

public class QuestTouchGroupButton : MonoBehaviour
{
	private const int OpenState = 0; //Field offset: 0x0
	private const int CloseState = 1; //Field offset: 0x0
	[SerializeField]
	private GameObject[] _groupContainer; //Field offset: 0x20
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x28
	[SerializeField]
	private Button _activatorButton; //Field offset: 0x30

	public QuestTouchGroupButton() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnSwitch() { }

	private void OpenContainers() { }

	public void SetActive(bool active) { }

}

