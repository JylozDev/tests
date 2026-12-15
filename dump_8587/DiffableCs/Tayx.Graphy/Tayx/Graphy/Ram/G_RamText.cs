namespace Tayx.Graphy.Ram;

public class G_RamText : MonoBehaviour
{
	[SerializeField]
	private Text m_allocatedSystemMemorySizeText; //Field offset: 0x20
	[SerializeField]
	private Text m_reservedSystemMemorySizeText; //Field offset: 0x28
	[SerializeField]
	private Text m_monoSystemMemorySizeText; //Field offset: 0x30
	private GraphyManager m_graphyManager; //Field offset: 0x38
	private G_RamMonitor m_ramMonitor; //Field offset: 0x40
	private float m_updateRate; //Field offset: 0x48
	private float m_deltaTime; //Field offset: 0x4C

	public G_RamText() { }

	private void Awake() { }

	private void Init() { }

	private void Update() { }

	public void UpdateParameters() { }

}

