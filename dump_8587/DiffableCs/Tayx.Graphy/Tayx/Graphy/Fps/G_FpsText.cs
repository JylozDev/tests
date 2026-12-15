namespace Tayx.Graphy.Fps;

public class G_FpsText : MonoBehaviour
{
	private const string m_msStringFormat = "0.0"; //Field offset: 0x0
	[SerializeField]
	private Text m_fpsText; //Field offset: 0x20
	[SerializeField]
	private Text m_msText; //Field offset: 0x28
	[SerializeField]
	private Text m_avgFpsText; //Field offset: 0x30
	[SerializeField]
	private Text m_onePercentFpsText; //Field offset: 0x38
	[SerializeField]
	private Text m_zero1PercentFpsText; //Field offset: 0x40
	private GraphyManager m_graphyManager; //Field offset: 0x48
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x50
	private int m_updateRate; //Field offset: 0x58
	private int m_frameCount; //Field offset: 0x5C
	private float m_deltaTime; //Field offset: 0x60
	private float m_fps; //Field offset: 0x64
	private float m_ms; //Field offset: 0x68

	public G_FpsText() { }

	private void Awake() { }

	private void Init() { }

	private void SetFpsRelatedTextColor(Text text, float fps) { }

	private void Update() { }

	public void UpdateParameters() { }

}

