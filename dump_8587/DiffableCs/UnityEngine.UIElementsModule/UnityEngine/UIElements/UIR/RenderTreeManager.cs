namespace UnityEngine.UIElements.UIR;

internal class RenderTreeManager : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RenderChainCommand> <>9__40_0; //Field offset: 0x8
		public static Action<RenderChainCommand> <>9__40_1; //Field offset: 0x10
		public static Func<ExtraRenderData> <>9__40_2; //Field offset: 0x18
		public static Func<RenderData> <>9__40_3; //Field offset: 0x20
		public static Func<RenderTree> <>9__40_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal RenderChainCommand <.ctor>b__40_0() { }

		internal void <.ctor>b__40_1(RenderChainCommand cmd) { }

		internal ExtraRenderData <.ctor>b__40_2() { }

		internal RenderData <.ctor>b__40_3() { }

		internal RenderTree <.ctor>b__40_4() { }

	}

	public struct ElementInsertionData
	{
		public VisualElement element; //Field offset: 0x0
		public bool canceled; //Field offset: 0x8

	}

	public class VisualChangesProcessor : IDisposable
	{
		private struct EntryProcessingInfo
		{
			public RenderData renderData; //Field offset: 0x0
			public VisualsProcessingType type; //Field offset: 0x8
			public Entry rootEntry; //Field offset: 0x10

		}

		private enum VisualsProcessingType : int
		{
			Head = 0,
			Tail = 1,
		}

		private static readonly ProfilerMarker k_GenerateEntriesMarker; //Field offset: 0x0
		private static readonly ProfilerMarker k_ConvertEntriesToCommandsMarker; //Field offset: 0x8
		private static readonly ProfilerMarker k_UpdateOpacityIdMarker; //Field offset: 0x10
		private RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
		private MeshGenerationContext m_MeshGenerationContext; //Field offset: 0x18
		private BaseElementBuilder m_ElementBuilder; //Field offset: 0x20
		private List<EntryProcessingInfo> m_EntryProcessingList; //Field offset: 0x28
		private List<EntryProcessor> m_Processors; //Field offset: 0x30
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <disposed>k__BackingField; //Field offset: 0x38

		protected private bool disposed
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public BaseElementBuilder elementBuilder
		{
			 get { } //Length: 5
		}

		public MeshGenerationContext meshGenerationContext
		{
			 get { } //Length: 5
		}

		private static VisualChangesProcessor() { }

		public VisualChangesProcessor(RenderTreeManager renderTreeManager) { }

		public void ConvertEntriesToCommands(ref ChainBuilderStats stats) { }

		private void DepthFirstOnVisualsChanged(RenderData renderData, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats) { }

		public override void Dispose() { }

		protected void Dispose(bool disposing) { }

		private static void DoUpdateOpacityId(RenderData renderData, RenderTreeManager renderTreeManager, MeshHandle mesh) { }

		[CompilerGenerated]
		protected bool get_disposed() { }

		public BaseElementBuilder get_elementBuilder() { }

		public MeshGenerationContext get_meshGenerationContext() { }

		public void ProcessOnVisualsChanged(RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

		public void ScheduleMeshGenerationJobs() { }

		[CompilerGenerated]
		private void set_disposed(bool value) { }

		public static void UpdateOpacityId(RenderData renderData, RenderTreeManager renderTreeManager) { }

		private static void UpdateWorldFlipsWinding(RenderData renderData) { }

	}

	private static EntryPool s_SharedEntryPool; //Field offset: 0x0
	private static readonly ProfilerMarker k_MarkerProcess; //Field offset: 0x8
	private static readonly ProfilerMarker k_MarkerSerialize; //Field offset: 0x10
	private RenderTreeCompositor m_Compositor; //Field offset: 0x10
	private VisualChangesProcessor m_VisualChangesProcessor; //Field offset: 0x18
	private LinkedPool<RenderChainCommand> m_CommandPool; //Field offset: 0x20
	private LinkedPool<ExtraRenderData> m_ExtraDataPool; //Field offset: 0x28
	private BasicNodePool<MeshHandle> m_MeshHandleNodePool; //Field offset: 0x30
	private BasicNodePool<GraphicEntry> m_GraphicEntryPool; //Field offset: 0x38
	private Dictionary<RenderData, ExtraRenderData> m_ExtraData; //Field offset: 0x40
	internal List<ElementInsertionData> m_InsertionList; //Field offset: 0x48
	private MeshGenerationDeferrer m_MeshGenerationDeferrer; //Field offset: 0x50
	private Material m_DefaultMat; //Field offset: 0x58
	private bool m_BlockDirtyRegistration; //Field offset: 0x60
	private ChainBuilderStats m_Stats; //Field offset: 0x64
	private uint m_StatsElementsAdded; //Field offset: 0xC0
	private uint m_StatsElementsRemoved; //Field offset: 0xC4
	private TextureRegistry m_TextureRegistry; //Field offset: 0xC8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private OpacityIdAccelerator <opacityIdAccelerator>k__BackingField; //Field offset: 0xD0
	private ObjectPool<RenderData> m_RenderDataPool; //Field offset: 0xD8
	private ObjectPool<RenderTree> m_RenderTreePool; //Field offset: 0xE0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <blockDirtyRegistration>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TextureSlotCount <textureSlotCount>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0xF0
	private RenderTree m_RootRenderTree; //Field offset: 0xF8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private BaseVisualElementPanel <panel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private UIRenderDevice <device>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AtlasBase <atlas>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private VectorImageManager <vectorImageManager>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TempMeshAllocatorImpl <tempMeshAllocator>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly MeshWriteDataPool <meshWriteDataPool>k__BackingField; //Field offset: 0x128
	public EntryRecorder entryRecorder; //Field offset: 0x130
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private MeshGenerationNodeManager <meshGenerationNodeManager>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private JobManager <jobManager>k__BackingField; //Field offset: 0x140
	internal UIRVEShaderInfoAllocator shaderInfoAllocator; //Field offset: 0x148
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <drawStats>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <drawInCameras>k__BackingField; //Field offset: 0x151
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <isFlat>k__BackingField; //Field offset: 0x152
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <forceGammaRendering>k__BackingField; //Field offset: 0x153

	internal AtlasBase atlas
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal UIRenderDevice device
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool drawInCameras
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool drawStats
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public BaseElementBuilder elementBuilder
	{
		 get { } //Length: 27
	}

	internal EntryPool entryPool
	{
		internal get { } //Length: 78
	}

	public bool forceGammaRendering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal bool isFlat
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal JobManager jobManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public MeshGenerationDeferrer meshGenerationDeferrer
	{
		 get { } //Length: 5
	}

	public private MeshGenerationNodeManager meshGenerationNodeManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal MeshWriteDataPool meshWriteDataPool
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public private OpacityIdAccelerator opacityIdAccelerator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal BaseVisualElementPanel panel
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal RenderTree rootRenderTree
	{
		internal set { } //Length: 127
	}

	internal ChainBuilderStats statsByRef
	{
		internal get { } //Length: 5
	}

	internal TempMeshAllocatorImpl tempMeshAllocator
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal TextureRegistry textureRegistry
	{
		internal get { } //Length: 8
	}

	public TextureSlotCount textureSlotCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal VectorImageManager vectorImageManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal VisualChangesProcessor visualChangesProcessor
	{
		internal get { } //Length: 5
	}

	private static RenderTreeManager() { }

	public RenderTreeManager(BaseVisualElementPanel panel) { }

	internal RenderChainCommand AllocCommand() { }

	public void CancelInsertion(VisualElement ve) { }

	private void DepthFirstProcessChanges(RenderTree renderTree) { }

	private void DepthFirstRepaintTextured(RenderData renderData) { }

	private void DepthFirstRepaintTextured(RenderTree renderTree) { }

	public override void Dispose() { }

	protected void Dispose(bool disposing) { }

	private void DrawStats() { }

	internal void FreeCommand(RenderChainCommand cmd) { }

	public void FreeExtraData(RenderData renderData) { }

	public void FreeExtraMeshes(RenderData renderData) { }

	[CompilerGenerated]
	internal AtlasBase get_atlas() { }

	[CompilerGenerated]
	internal UIRenderDevice get_device() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	internal bool get_drawInCameras() { }

	[CompilerGenerated]
	internal bool get_drawStats() { }

	public BaseElementBuilder get_elementBuilder() { }

	internal EntryPool get_entryPool() { }

	[CompilerGenerated]
	public bool get_forceGammaRendering() { }

	[CompilerGenerated]
	internal bool get_isFlat() { }

	[CompilerGenerated]
	internal JobManager get_jobManager() { }

	public MeshGenerationDeferrer get_meshGenerationDeferrer() { }

	[CompilerGenerated]
	public MeshGenerationNodeManager get_meshGenerationNodeManager() { }

	[CompilerGenerated]
	internal MeshWriteDataPool get_meshWriteDataPool() { }

	[CompilerGenerated]
	public OpacityIdAccelerator get_opacityIdAccelerator() { }

	[CompilerGenerated]
	internal BaseVisualElementPanel get_panel() { }

	internal ChainBuilderStats get_statsByRef() { }

	[CompilerGenerated]
	internal TempMeshAllocatorImpl get_tempMeshAllocator() { }

	internal TextureRegistry get_textureRegistry() { }

	[CompilerGenerated]
	public TextureSlotCount get_textureSlotCount() { }

	[CompilerGenerated]
	internal VectorImageManager get_vectorImageManager() { }

	internal VisualChangesProcessor get_visualChangesProcessor() { }

	public ExtraRenderData GetOrAddExtraData(RenderData renderData) { }

	internal RenderData GetPooledRenderData() { }

	internal RenderTree GetPooledRenderTree(RenderTreeManager renderTreeManager, RenderData rootRenderData) { }

	public void InsertExtraMesh(RenderData renderData, MeshHandle mesh) { }

	public void InsertTexture(RenderData renderData, Texture src, TextureId id, bool isAtlas) { }

	public void InsertVectorImage(RenderData renderData, VectorImage vi) { }

	public void ProcessChanges() { }

	private void ProcessChildAdded(VisualElement ve) { }

	private void RegisterDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypes, RenderDataDirtyTypeClasses dirtyClasses) { }

	private void RenderNestedTrees() { }

	public void RenderRootTree() { }

	public void RenderSingleTree(RenderTree renderTree, RenderTexture nestedTreeRT, RectInt nestedTreeViewport, Rect bounds, float treePixelsPerPoint = 0) { }

	internal void RepaintTexturedElements() { }

	public void ResetGraphicEntries(RenderData renderData) { }

	internal void ReturnPoolRenderData(RenderData data) { }

	internal void ReturnPoolRenderTree(RenderTree tree) { }

	private static void ReverseDepthFirstDisposeRenderTrees(RenderTree renderTree) { }

	private void SerializeRootTreeCommands() { }

	[CompilerGenerated]
	private void set_atlas(AtlasBase value) { }

	[CompilerGenerated]
	private void set_device(UIRenderDevice value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	internal void set_drawStats(bool value) { }

	[CompilerGenerated]
	private void set_jobManager(JobManager value) { }

	[CompilerGenerated]
	private void set_meshGenerationNodeManager(MeshGenerationNodeManager value) { }

	[CompilerGenerated]
	private void set_opacityIdAccelerator(OpacityIdAccelerator value) { }

	[CompilerGenerated]
	private void set_panel(BaseVisualElementPanel value) { }

	internal void set_rootRenderTree(RenderTree value) { }

	[CompilerGenerated]
	private void set_tempMeshAllocator(TempMeshAllocatorImpl value) { }

	[CompilerGenerated]
	public void set_textureSlotCount(TextureSlotCount value) { }

	[CompilerGenerated]
	private void set_vectorImageManager(VectorImageManager value) { }

	public void UIEOnChildAdded(VisualElement ve) { }

	public void UIEOnChildRemoving(VisualElement ve) { }

	public void UIEOnChildrenReordered(VisualElement ve) { }

	public void UIEOnClippingChanged(VisualElement ve, bool hierarchical) { }

	public void UIEOnColorChanged(VisualElement ve) { }

	public void UIEOnDisableRenderingChanged(VisualElement ve) { }

	public void UIEOnOpacityChanged(VisualElement ve, bool hierarchical = false) { }

	public void UIEOnRenderHintsChanged(VisualElement ve) { }

	public void UIEOnTransformOrSizeChanged(VisualElement ve, bool transformChanged, bool clipRectSizeChanged) { }

	public void UIEOnVisualsChanged(VisualElement ve, bool hierarchical) { }

}

