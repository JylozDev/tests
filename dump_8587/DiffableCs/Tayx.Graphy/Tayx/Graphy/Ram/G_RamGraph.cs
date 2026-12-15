namespace Tayx.Graphy.Ram;

public class G_RamGraph : G_Graph
{
	[SerializeField]
	private Image m_imageAllocated; //Field offset: 0x20
	[SerializeField]
	private Image m_imageReserved; //Field offset: 0x28
	[SerializeField]
	private Image m_imageMono; //Field offset: 0x30
	[SerializeField]
	private Shader ShaderFull; //Field offset: 0x38
	[SerializeField]
	private Shader ShaderLight; //Field offset: 0x40
	[SerializeField]
	private bool m_isInitialized; //Field offset: 0x48
	private GraphyManager m_graphyManager; //Field offset: 0x50
	private G_RamMonitor m_ramMonitor; //Field offset: 0x58
	private int m_resolution; //Field offset: 0x60
	private G_GraphShader m_shaderGraphAllocated; //Field offset: 0x68
	private G_GraphShader m_shaderGraphReserved; //Field offset: 0x70
	private G_GraphShader m_shaderGraphMono; //Field offset: 0x78
	private Single[] m_allocatedArray; //Field offset: 0x80
	private Single[] m_reservedArray; //Field offset: 0x88
	private Single[] m_monoArray; //Field offset: 0x90
	private float m_highestMemory; //Field offset: 0x98

	public G_RamGraph() { }

	protected virtual void CreatePoints() { }

	private void Init() { }

	private void Update() { }

	protected virtual void UpdateGraph() { }

	public void UpdateParameters() { }

}

