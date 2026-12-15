namespace UnityEngine.UIElements.UIR;

internal class CommandListManager : IDisposable
{
	private readonly IntPtr m_VertexDecl; //Field offset: 0x10
	private readonly IntPtr m_DefaultStencilState; //Field offset: 0x18
	private uint m_CurrentIndex; //Field offset: 0x20
	private Stack<CommandList> m_CommandListPool; //Field offset: 0x28
	private CommandList m_DefaultCommandList; //Field offset: 0x30
	private List<CommandList>[] m_CommandListsArray; //Field offset: 0x38
	private List<CommandList> m_CurrentFrameCommandLists; //Field offset: 0x40
	private List<UIRenderer> m_UIRenderersWithDrawCallData; //Field offset: 0x48
	private TextureSlotCount m_TextureSlotCount; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0x54

	public CommandList defaultCommandList
	{
		 get { } //Length: 5
	}

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CommandListManager(IntPtr vertexDecl, IntPtr defaultStencilState) { }

	public void AdvanceFrame() { }

	public void BeginSerialize(TextureSlotCount textureSlotCount) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	public void EndSerialize() { }

	public CommandList get_defaultCommandList() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public CommandList GetOrCreateCommandList(VisualElement owner, Material material, CommandFlags commandFlags) { }

	public void ResetUIRendererDrawCallData() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

