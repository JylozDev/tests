namespace Tayx.Graphy.Audio;

public class G_AudioGraph : G_Graph
{
	[SerializeField]
	private Image m_imageGraph; //Field offset: 0x20
	[SerializeField]
	private Image m_imageGraphHighestValues; //Field offset: 0x28
	[SerializeField]
	private Shader ShaderFull; //Field offset: 0x30
	[SerializeField]
	private Shader ShaderLight; //Field offset: 0x38
	[SerializeField]
	private bool m_isInitialized; //Field offset: 0x40
	private GraphyManager m_graphyManager; //Field offset: 0x48
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x50
	private int m_resolution; //Field offset: 0x58
	private G_GraphShader m_shaderGraph; //Field offset: 0x60
	private G_GraphShader m_shaderGraphHighestValues; //Field offset: 0x68
	private Single[] m_graphArray; //Field offset: 0x70
	private Single[] m_graphArrayHighestValue; //Field offset: 0x78

	public G_AudioGraph() { }

	protected virtual void CreatePoints() { }

	private void Init() { }

	private void OnEnable() { }

	private void Update() { }

	protected virtual void UpdateGraph() { }

	public void UpdateParameters() { }

}

