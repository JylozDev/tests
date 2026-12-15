namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal class NativePassCompiler : IDisposable
{
	public enum NativeCompilerProfileId : int
	{
		NRPRGComp_PrepareNativePass = 0,
		NRPRGComp_SetupContextData = 1,
		NRPRGComp_BuildGraph = 2,
		NRPRGComp_CullNodes = 3,
		NRPRGComp_TryMergeNativePasses = 4,
		NRPRGComp_FindResourceUsageRanges = 5,
		NRPRGComp_DetectMemorylessResources = 6,
		NRPRGComp_PropagateTextureUVOrigin = 7,
		NRPRGComp_ExecuteInitializeResources = 8,
		NRPRGComp_ExecuteBeginRenderpassCommand = 9,
		NRPRGComp_ExecuteDestroyResources = 10,
	}

	public struct RenderGraphInputInfo
	{
		public RenderGraphResourceRegistry m_ResourcesForDebugOnly; //Field offset: 0x0
		public List<RenderGraphPass> m_RenderPasses; //Field offset: 0x8
		public string debugName; //Field offset: 0x10
		public bool disablePassCulling; //Field offset: 0x18
		public bool disablePassMerging; //Field offset: 0x19
		public RenderTextureUVOriginStrategy renderTextureUVOriginStrategy; //Field offset: 0x1C

	}

	internal const int k_EstimatedPassCount = 100; //Field offset: 0x0
	internal const int k_MaxSubpass = 8; //Field offset: 0x0
	internal static bool s_ForceGenerateAuditsForTests; //Field offset: 0x0
	private const int ArbitraryMaxNbMergedPasses = 16; //Field offset: 0x0
	internal RenderGraphInputInfo graph; //Field offset: 0x10
	internal CompilerContextData contextData; //Field offset: 0x30
	internal CompilerContextData defaultContextData; //Field offset: 0x38
	internal CommandBuffer previousCommandBuffer; //Field offset: 0x40
	private Stack<Int32> m_HasSideEffectPassIdCullingStack; //Field offset: 0x48
	private List<Stack`1<ResourceHandle>> m_UnusedVersionedResourceIdCullingStacks; //Field offset: 0x50
	private Dictionary<Int32, List`1<ResourceHandle>> m_DelayedLastUseListPerPassMap; //Field offset: 0x58
	private RenderGraphCompilationCache m_CompilationCache; //Field offset: 0x60
	private RenderTargetIdentifier[][] m_TempMRTArrays; //Field offset: 0x68
	private NativeList<AttachmentDescriptor> m_BeginRenderPassAttachments; //Field offset: 0x70
	private DynamicArray<Name> graphPassNamesForDebug; //Field offset: 0x78

	public NativePassCompiler(RenderGraphCompilationCache cache) { }

	private void AddDelayedLastUseToPass(in ResourceHandle releaseResource, int passId) { }

	public void AddLastUseFromDelayedList(ref PassData passData) { }

	private void BuildGraph() { }

	public void Cleanup() { }

	public void Clear(bool clearContextData) { }

	private void ClearDelayedLastUseListAtPass(int passId) { }

	public void Compile(RenderGraphResourceRegistry resources) { }

	private void CullRenderGraphPassesWritingOnlyUnusedResources() { }

	private void CullUnusedRenderGraphPasses() { }

	private void DetectMemoryLessResources() { }

	private void DetermineLoadStoreActions(ref NativePassData nativePass) { }

	public override void Dispose() { }

	private void EndRenderGraphPass(ref InternalRenderGraphContext rgContext, ref PassData passData, ref bool inRenderPass, RenderGraphResourceRegistry resources, bool nrpBegan) { }

	internal void ExecuteBeginRenderPass(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, ref NativePassData nativePass) { }

	private void ExecuteDestroyResource(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, ref PassData pass) { }

	public void ExecuteGraph(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, in List<RenderGraphPass>& passes) { }

	private bool ExecuteInitializeResource(InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, in PassData pass) { }

	internal void ExecuteRenderGraphPass(ref InternalRenderGraphContext rgContext, RenderGraphResourceRegistry resources, RenderGraphPass pass) { }

	internal void ExecuteSetRandomWriteTarget(in CommandBuffer cmd, RenderGraphResourceRegistry resources, int index, in ResourceHandle resource, bool preserveCounterValue = true) { }

	private void ExecuteSetRenderTargets(RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	protected virtual void Finalize() { }

	private int FindFirstNonCulledPassIdGoingBackward(int startPassId, bool startPassIsIncluded) { }

	private bool FindFirstPassIdOnGraphicsQueueAwaitingFenceGoingForward(ref PassData startAsyncPass, out int firstPassIdAwaiting) { }

	private void FindResourceUsageRangeAndSynchronization() { }

	internal void GenerateNativeCompilerDebugData(ref DebugData debugData) { }

	private void HandleExtendedFeatureFlags() { }

	public bool Initialize(RenderGraphResourceRegistry resources, List<RenderGraphPass> renderPasses, RenderGraphDebugParams debugParams, string debugName, bool useCompilationCaching, int graphHash, int frameIndex, RenderTextureUVOriginStrategy renderTextureUVOriginStrategy) { }

	private static string InjectSpaces(string camelCaseString) { }

	private static bool IsGlobalTextureInPass(RenderGraphPass pass, in ResourceHandle handle) { }

	internal static bool IsSameNativeSubPass(ref SubPassDescriptor a, ref SubPassDescriptor b) { }

	private static AttachmentInfo MakeAttachmentInfo(CompilerContextData ctx, in NativePassData nativePass, int attachmentIndex) { }

	internal static string MakePassBreakInfoMessage(CompilerContextData ctx, in NativePassData nativePass) { }

	internal static string MakePassMergeMessage(CompilerContextData ctx, in PassData pass, in PassData prevPass, in PassBreakAudit mergeResult) { }

	private void PrepareNativeRenderPasses() { }

	private void PropagateTextureUVOrigin() { }

	private void SetPassStatesForNativePass(int nativePassId) { }

	private void SetupContextData(RenderGraphResourceRegistry resources) { }

	private void TryMergeNativePasses() { }

	private bool TrySetupRasterFragmentList(ref PassData ctxPass, ref RenderGraphPass inputPass, out string errorMessage) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateAttachment(in RenderTargetInfo attRenderTargetInfo, RenderGraphResourceRegistry resources, int nativePassWidth, int nativePassHeight, int nativePassMSAASamples, bool isVrs, bool isShaderResolve) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidateNativePass(in NativePassData nativePass, int width, int height, int depth, int samples, int attachmentCount) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void ValidatePasses() { }

}

