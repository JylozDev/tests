namespace UnityEngine.UIElements.UIR;

internal class UIRenderDevice : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MeshHandle> <>9__53_0; //Field offset: 0x8
		public static Action<MeshHandle> <>9__53_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal MeshHandle <.ctor>b__53_0() { }

		internal void <.ctor>b__53_1(MeshHandle mh) { }

	}

	private struct AllocToFree
	{
		public Alloc alloc; //Field offset: 0x0
		public Page page; //Field offset: 0x18
		public bool vertices; //Field offset: 0x20

	}

	public struct AllocToUpdate
	{
		public uint id; //Field offset: 0x0
		public uint allocTime; //Field offset: 0x4
		public MeshHandle meshHandle; //Field offset: 0x8
		public Alloc permAllocVerts; //Field offset: 0x10
		public Alloc permAllocIndices; //Field offset: 0x28
		public Page permPage; //Field offset: 0x40
		public bool copyBackIndices; //Field offset: 0x48

	}

	private struct DeviceToFree
	{
		public uint handle; //Field offset: 0x0
		public Page page; //Field offset: 0x8
		public CommandListManager commandListManager; //Field offset: 0x10

		public void Dispose() { }

	}

	public struct DrawStatistics
	{
		public int currentFrameIndex; //Field offset: 0x0
		public uint totalIndices; //Field offset: 0x4
		public uint commandCount; //Field offset: 0x8
		public uint skippedCommandCount; //Field offset: 0xC
		public uint drawCommandCount; //Field offset: 0x10
		public uint disableCommandCount; //Field offset: 0x14
		public uint materialSetCount; //Field offset: 0x18
		public uint drawRangeCount; //Field offset: 0x1C
		public uint drawRangeCallCount; //Field offset: 0x20
		public uint immediateDraws; //Field offset: 0x24
		public uint stencilRefChanges; //Field offset: 0x28

	}

	[Flags]
	private enum EvaluationFlags : int
	{
		None = 0,
		MustApplyMaterial = 1,
		MustApplyBatchProps = 2,
		MustApplyStencil = 4,
		ForceRenderTypeBitOffset = 3,
		ForceRenderTypeSolid = 8,
		ForceRenderTypeTextured = 16,
		ForceRenderTypeText = 24,
		ForceRenderTypeSvgGradient = 32,
		ForceRenderTypeBits = 56,
		TextureSlotCountBitOffset = 6,
		TextureSlotCount1 = 64,
		TextureSlotCount2 = 128,
		TextureSlotCount4 = 192,
		TextureSlotCount8 = 256,
		TextureSlotCountBits = 448,
		IsSerializing = 512,
		IsRenderingNestedTreeRT = 1024,
	}

	private struct EvaluationState
	{
		public CommandList activeCommandList; //Field offset: 0x0
		public MaterialPropertyBlock constantProps; //Field offset: 0x8
		public MaterialPropertyBlock batchProps; //Field offset: 0x10
		public MaterialPropertyBlock userProps; //Field offset: 0x18
		public Material material; //Field offset: 0x20
		public int stencilRef; //Field offset: 0x28
		public Page curPage; //Field offset: 0x30
		public EvaluationFlags flags; //Field offset: 0x38
		public VisualElement commandListOwner; //Field offset: 0x40

	}

	internal const uint k_MaxQueuedFrameCount = 4; //Field offset: 0x0
	internal const int k_PruneEmptyPageFrameCount = 60; //Field offset: 0x0
	private static LinkedList<DeviceToFree> m_DeviceFreeQueue; //Field offset: 0x0
	private static int m_ActiveDeviceCount; //Field offset: 0x8
	private static bool m_SubscribedToNotifications; //Field offset: 0xC
	private static bool m_SynchronousFree; //Field offset: 0xD
	private static readonly int s_GradientSettingsTexID; //Field offset: 0x10
	private static readonly int s_ShaderInfoTexID; //Field offset: 0x14
	private static ProfilerMarker s_MarkerAllocate; //Field offset: 0x18
	private static ProfilerMarker s_MarkerFree; //Field offset: 0x20
	private static ProfilerMarker s_MarkerAdvanceFrame; //Field offset: 0x28
	private static ProfilerMarker s_MarkerFence; //Field offset: 0x30
	private static ProfilerMarker s_MarkerBeforeDraw; //Field offset: 0x38
	private static readonly Int32[] s_EvaluationFlagsToTextureSlotCount; //Field offset: 0x40
	private static readonly Int32[] s_TextureSlotCountToEvaluationFlags; //Field offset: 0x48
	private IntPtr m_DefaultStencilState; //Field offset: 0x10
	private IntPtr m_VertexDecl; //Field offset: 0x18
	private Page m_FirstPage; //Field offset: 0x20
	private uint m_NextPageVertexCount; //Field offset: 0x28
	private uint m_LargeMeshVertexCount; //Field offset: 0x2C
	private float m_IndexToVertexCountRatio; //Field offset: 0x30
	private List<List`1<AllocToFree>> m_DeferredFrees; //Field offset: 0x38
	private List<List`1<AllocToUpdate>> m_Updates; //Field offset: 0x40
	private List<MeshHandle> m_MeshesPendingFree; //Field offset: 0x48
	private CommandListManager m_CommandListManager; //Field offset: 0x50
	private UInt32[] m_Fences; //Field offset: 0x58
	private MaterialPropertyBlock m_ConstantProps; //Field offset: 0x60
	private MaterialPropertyBlock m_BatchProps; //Field offset: 0x68
	private uint m_FrameIndex; //Field offset: 0x70
	private uint m_NextUpdateID; //Field offset: 0x74
	private DrawStatistics m_DrawStats; //Field offset: 0x78
	private bool m_RenderingInProgress; //Field offset: 0xA4
	private readonly LinkedPool<MeshHandle> m_MeshHandles; //Field offset: 0xA8
	private readonly DrawParams m_DrawParams; //Field offset: 0xB0
	private readonly TextureSlotManager m_TextureSlotManager; //Field offset: 0xB8
	private HashSet<Material> m_ScreenSpaceAlteredMaterials; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <breakBatches>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <isFlat>k__BackingField; //Field offset: 0xC9
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly bool <forceGammaRendering>k__BackingField; //Field offset: 0xCA
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0xCB

	internal bool breakBatches
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	protected private bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool forceGammaRendering
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool isFlat
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal static uint maxVerticesPerPage
	{
		internal get { } //Length: 6
	}

	private static UIRenderDevice() { }

	public UIRenderDevice(uint initialVertexCapacity = 0, uint initialIndexCapacity = 0, bool isFlat = true, bool forceGammaRendering = false) { }

	internal List<AllocToUpdate> ActiveUpdatesForMeshHandle(MeshHandle mesh) { }

	public void AdvanceFrame() { }

	public MeshHandle Allocate(uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset) { }

	private void Allocate(MeshHandle meshHandle, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, bool shortLived) { }

	private void ApplyBatchState(ref EvaluationState st) { }

	private void ApplyDrawCommandState(RenderChainCommand cmd, int textureSlot, Material newMat, bool newMatDiffers, MaterialPropertyBlock userProps, EvaluationFlags defaultTextureSlotCountFlags, bool kickRanges, Texture gradientSettings, Texture shaderInfo, ref EvaluationState st) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	private void DrawRanges(GPUBuffer<UInt16> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges, CommandList commandList) { }

	public void EvaluateChain(RenderChainCommand head, Material defaultMat, Texture gradientSettings, Texture shaderInfo, Nullable<Rect> scissor, Vector2 boundsMin, float pixelsPerPoint, bool isSerializing, TextureSlotCount defaultTextureSlotCount, bool isRenderingNestedTreeRT, ref Exception immediateException) { }

	private static int FlagsToTextureSlotCount(EvaluationFlags flags) { }

	internal static void FlushAllPendingDeviceDisposes() { }

	public void Free(MeshHandle mesh) { }

	internal DrawStatistics GatherDrawStatistics() { }

	[CompilerGenerated]
	internal bool get_breakBatches() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	internal bool get_forceGammaRendering() { }

	[CompilerGenerated]
	internal bool get_isFlat() { }

	internal static uint get_maxVerticesPerPage() { }

	private void InitializeConstantProperties(MaterialPropertyBlock constantProps, Texture gradientSettings, Texture shaderInfo) { }

	private void InitVertexDeclaration() { }

	private void KickRanges(DrawBufferRange* ranges, ref int rangesReady, ref int rangesStart, int rangesCount, Page curPage, CommandList commandList) { }

	private static void OnEngineUpdateGlobal() { }

	private static void OnFlushPendingResources() { }

	public void OnFrameRenderingBegin() { }

	internal static void PrepareForGfxDeviceRecreate() { }

	public static void ProcessDeviceFreeQueue() { }

	private void PruneUnusedPages() { }

	internal static NativeSlice<T> PtrToSlice(Void* p, int count) { }

	private void ResetScreenSpaceMaterials() { }

	[CompilerGenerated]
	internal void set_breakBatches(bool value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	private void SetupCommandList(ref EvaluationState st, Texture gradientSettings, Texture shaderInfo, CommandFlags commandFlags) { }

	private static EvaluationFlags TextureSlotCountToFlags(TextureSlotCount count) { }

	private bool TryAllocFromPage(Page page, uint vertexCount, uint indexCount, ref Alloc va, ref Alloc ia, bool shortLived) { }

	public void Update(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset) { }

	public void Update(MeshHandle mesh, uint vertexCount, out NativeSlice<Vertex>& vertexData) { }

	private void UpdateAfterGPUUsedData(MeshHandle mesh, uint vertexCount, uint indexCount, out NativeSlice<Vertex>& vertexData, out NativeSlice<UInt16>& indexData, out ushort indexOffset, out AllocToUpdate allocToUpdate, bool copyBackIndices) { }

	private void UpdateCopyBackIndices(MeshHandle mesh, bool copyBackIndices) { }

	private void UpdateFenceValue() { }

	private void WaitOnCpuFence(uint fence) { }

	internal static void WrapUpGfxDeviceRecreate() { }

}

