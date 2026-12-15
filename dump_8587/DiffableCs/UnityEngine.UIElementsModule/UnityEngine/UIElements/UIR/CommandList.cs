namespace UnityEngine.UIElements.UIR;

internal class CommandList : IDisposable
{
	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	public VisualElement m_Owner; //Field offset: 0x10
	public UIRenderer m_Renderer; //Field offset: 0x18
	private readonly IntPtr m_VertexDecl; //Field offset: 0x20
	private readonly IntPtr m_StencilState; //Field offset: 0x28
	public MaterialPropertyBlock constantProps; //Field offset: 0x30
	public GCHandle handle; //Field offset: 0x38
	public Material m_Material; //Field offset: 0x40
	public CommandFlags flags; //Field offset: 0x48
	private List<SerializedCommand> m_Commands; //Field offset: 0x50
	private Vector4[] m_GpuTextureData; //Field offset: 0x58
	private NativeList<DrawBufferRange> m_DrawRanges; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0x68

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static CommandList() { }

	public CommandList(IntPtr vertexDecl, IntPtr stencilState) { }

	public void ApplyBatchProps() { }

	public void ApplyUserProps(MaterialPropertyBlock userProps) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	public void DrawRanges(GPUBuffer<UInt16> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges) { }

	public void Execute() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public void Init(VisualElement owner, Material material, CommandFlags commandFlags) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public void SetTexture(int name, Texture texture, int gpuDataOffset, Vector4 gpuData0, Vector4 gpuData1) { }

}

