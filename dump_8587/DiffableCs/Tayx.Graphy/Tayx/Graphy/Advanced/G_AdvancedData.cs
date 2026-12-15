namespace Tayx.Graphy.Advanced;

public class G_AdvancedData : MonoBehaviour, IMovable, IModifiableState
{
	[SerializeField]
	private List<Image> m_backgroundImages; //Field offset: 0x20
	[SerializeField]
	private Text m_graphicsDeviceVersionText; //Field offset: 0x28
	[SerializeField]
	private Text m_processorTypeText; //Field offset: 0x30
	[SerializeField]
	private Text m_operatingSystemText; //Field offset: 0x38
	[SerializeField]
	private Text m_systemMemoryText; //Field offset: 0x40
	[SerializeField]
	private Text m_graphicsDeviceNameText; //Field offset: 0x48
	[SerializeField]
	private Text m_graphicsMemorySizeText; //Field offset: 0x50
	[SerializeField]
	private Text m_screenResolutionText; //Field offset: 0x58
	[SerializeField]
	private Text m_gameWindowResolutionText; //Field offset: 0x60
	[Range(1, 60)]
	[SerializeField]
	private float m_updateRate; //Field offset: 0x68
	private GraphyManager m_graphyManager; //Field offset: 0x70
	private RectTransform m_rectTransform; //Field offset: 0x78
	private float m_deltaTime; //Field offset: 0x80
	private StringBuilder m_sb; //Field offset: 0x88
	private ModuleState m_previousModuleState; //Field offset: 0x90
	private ModuleState m_currentModuleState; //Field offset: 0x94
	private readonly String[] m_windowStrings; //Field offset: 0x98

	public G_AdvancedData() { }

	private void Init() { }

	private void OnEnable() { }

	public void RefreshParameters() { }

	public void RestorePreviousState() { }

	public override void SetPosition(ModulePosition newModulePosition) { }

	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	private void Update() { }

	public void UpdateParameters() { }

}

