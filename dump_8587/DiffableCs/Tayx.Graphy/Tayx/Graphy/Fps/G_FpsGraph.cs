namespace Tayx.Graphy.Fps;

public class G_FpsGraph : G_Graph
{
	[SerializeField]
	private Image m_imageGraph; //Field offset: 0x20
	[SerializeField]
	private Shader ShaderFull; //Field offset: 0x28
	[SerializeField]
	private Shader ShaderLight; //Field offset: 0x30
	[SerializeField]
	private bool m_isInitialized; //Field offset: 0x38
	private GraphyManager m_graphyManager; //Field offset: 0x40
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x48
	private int m_resolution; //Field offset: 0x50
	private G_GraphShader m_shaderGraph; //Field offset: 0x58
	private Int32[] m_fpsArray; //Field offset: 0x60
	private int m_highestFps; //Field offset: 0x68

	public G_FpsGraph() { }

	protected virtual void CreatePoints() { }

	private void Init() { }

	private void Update() { }

	protected virtual void UpdateGraph() { }

	public void UpdateParameters() { }

}

