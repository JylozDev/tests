namespace Tayx.Graphy.Ram;

public class G_RamManager : MonoBehaviour, IMovable, IModifiableState
{
	[SerializeField]
	private GameObject m_ramGraphGameObject; //Field offset: 0x20
	[SerializeField]
	private List<Image> m_backgroundImages; //Field offset: 0x28
	private GraphyManager m_graphyManager; //Field offset: 0x30
	private G_RamGraph m_ramGraph; //Field offset: 0x38
	private G_RamText m_ramText; //Field offset: 0x40
	private RectTransform m_rectTransform; //Field offset: 0x48
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x50
	private ModuleState m_previousModuleState; //Field offset: 0x58
	private ModuleState m_currentModuleState; //Field offset: 0x5C

	public G_RamManager() { }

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

