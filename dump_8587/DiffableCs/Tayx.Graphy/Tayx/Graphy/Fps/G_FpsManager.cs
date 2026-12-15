namespace Tayx.Graphy.Fps;

public class G_FpsManager : MonoBehaviour, IMovable, IModifiableState
{
	[SerializeField]
	private GameObject m_fpsGraphGameObject; //Field offset: 0x20
	[SerializeField]
	private List<GameObject> m_nonBasicTextGameObjects; //Field offset: 0x28
	[SerializeField]
	private List<Image> m_backgroundImages; //Field offset: 0x30
	private GraphyManager m_graphyManager; //Field offset: 0x38
	private G_FpsGraph m_fpsGraph; //Field offset: 0x40
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x48
	private G_FpsText m_fpsText; //Field offset: 0x50
	private RectTransform m_rectTransform; //Field offset: 0x58
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x60
	private ModuleState m_previousModuleState; //Field offset: 0x68
	private ModuleState m_currentModuleState; //Field offset: 0x6C

	public G_FpsManager() { }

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

