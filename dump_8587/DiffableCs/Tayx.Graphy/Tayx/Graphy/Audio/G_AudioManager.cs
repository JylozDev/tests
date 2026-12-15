namespace Tayx.Graphy.Audio;

public class G_AudioManager : MonoBehaviour, IMovable, IModifiableState
{
	[SerializeField]
	private GameObject m_audioGraphGameObject; //Field offset: 0x20
	[SerializeField]
	private Text m_audioDbText; //Field offset: 0x28
	[SerializeField]
	private List<Image> m_backgroundImages; //Field offset: 0x30
	private GraphyManager m_graphyManager; //Field offset: 0x38
	private G_AudioGraph m_audioGraph; //Field offset: 0x40
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x48
	private G_AudioText m_audioText; //Field offset: 0x50
	private RectTransform m_rectTransform; //Field offset: 0x58
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x60
	private ModuleState m_previousModuleState; //Field offset: 0x68
	private ModuleState m_currentModuleState; //Field offset: 0x6C

	public G_AudioManager() { }

	private void Awake() { }

	private void Init() { }

	public void RefreshParameters() { }

	public void RestorePreviousState() { }

	private void SetGraphActive(bool active) { }

	public override void SetPosition(ModulePosition newModulePosition) { }

	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	private void Start() { }

	public void UpdateParameters() { }

}

