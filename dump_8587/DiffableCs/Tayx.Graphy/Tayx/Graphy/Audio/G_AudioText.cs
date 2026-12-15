namespace Tayx.Graphy.Audio;

public class G_AudioText : MonoBehaviour
{
	[SerializeField]
	private Text m_DBText; //Field offset: 0x20
	private GraphyManager m_graphyManager; //Field offset: 0x28
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x30
	private int m_updateRate; //Field offset: 0x38
	private float m_deltaTimeOffset; //Field offset: 0x3C

	public G_AudioText() { }

	private void Awake() { }

	private void Init() { }

	private void Update() { }

	public void UpdateParameters() { }

}

