namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public class RenderGraph
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<ProfilingScopePassData, UnsafeGraphContext> <>9__134_0; //Field offset: 0x8
		public static BaseRenderFunc<ProfilingScopePassData, UnsafeGraphContext> <>9__135_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <BeginProfilingSampler>b__134_0(ProfilingScopePassData data, UnsafeGraphContext ctx) { }

		internal void <EndProfilingSampler>b__135_0(ProfilingScopePassData data, UnsafeGraphContext ctx) { }

	}

	public class CompiledGraph : ICompiledGraph
	{
		public DynamicArray<CompiledResourceInfo>[] compiledResourcesInfos; //Field offset: 0x10
		public DynamicArray<CompiledPassInfo> compiledPassInfos; //Field offset: 0x18
		public int lastExecutionFrame; //Field offset: 0x20

		public CompiledGraph() { }

		public override void Clear() { }

		public void InitializeCompilationData(List<RenderGraphPass> passes, RenderGraphResourceRegistry resources) { }

		private void InitResourceInfosData(DynamicArray<CompiledResourceInfo> resourceInfos, int count) { }

	}

	[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	public struct CompiledPassInfo
	{
		public string name; //Field offset: 0x0
		public int index; //Field offset: 0x8
		public List<Int32>[] resourceCreateList; //Field offset: 0x10
		public List<Int32>[] resourceReleaseList; //Field offset: 0x18
		public GraphicsFence fence; //Field offset: 0x20
		public int refCount; //Field offset: 0x30
		public int syncToPassIndex; //Field offset: 0x34
		public int syncFromPassIndex; //Field offset: 0x38
		public bool enableAsyncCompute; //Field offset: 0x3C
		public bool allowPassCulling; //Field offset: 0x3D
		public bool needGraphicsFence; //Field offset: 0x3E
		public bool culled; //Field offset: 0x3F
		public bool culledByRendererList; //Field offset: 0x40
		public bool hasSideEffect; //Field offset: 0x41
		public bool enableFoveatedRasterization; //Field offset: 0x42
		public ExtendedFeatureFlags extendedFeatureFlags; //Field offset: 0x44
		public bool hasShadingRateImage; //Field offset: 0x48
		public bool hasShadingRateStates; //Field offset: 0x49

		public void Reset(RenderGraphPass pass, int index) { }

	}

	public struct CompiledResourceInfo
	{
		public List<Int32> producers; //Field offset: 0x0
		public List<Int32> consumers; //Field offset: 0x8
		public int refCount; //Field offset: 0x10
		public bool imported; //Field offset: 0x14

		public void Reset() { }

	}

	public class DebugData
	{
		internal class BufferResourceData
		{
			public int count; //Field offset: 0x10
			public int stride; //Field offset: 0x14
			public Target target; //Field offset: 0x18
			public UsageFlags usage; //Field offset: 0x1C

			public BufferResourceData() { }

		}

		[DebuggerDisplay("PassDebug: {name}")]
		internal struct PassData
		{
			internal class NRPInfo
			{
				internal class NativeRenderPassInfo
				{
					internal class AttachmentInfo
					{
						public string resourceName; //Field offset: 0x10
						public string loadReason; //Field offset: 0x18
						public string storeReason; //Field offset: 0x20
						public string storeMsaaReason; //Field offset: 0x28
						public int attachmentIndex; //Field offset: 0x30
						public SerializableNativePassAttachment attachment; //Field offset: 0x38

						public AttachmentInfo() { }

					}

					internal struct PassCompatibilityInfo
					{
						public string message; //Field offset: 0x0
						public bool isCompatible; //Field offset: 0x8

					}

					public string passBreakReasoning; //Field offset: 0x10
					public List<AttachmentInfo> attachmentInfos; //Field offset: 0x18
					public SerializedDictionary<Int32, PassCompatibilityInfo> passCompatibility; //Field offset: 0x20
					public List<Int32> mergedPassIds; //Field offset: 0x28

					public NativeRenderPassInfo() { }

				}

				[SerializeReference]
				public NativeRenderPassInfo nativePassInfo; //Field offset: 0x10
				public List<Int32> textureFBFetchList; //Field offset: 0x18
				public List<Int32> setGlobals; //Field offset: 0x20
				public int width; //Field offset: 0x28
				public int height; //Field offset: 0x2C
				public int volumeDepth; //Field offset: 0x30
				public int samples; //Field offset: 0x34
				public bool hasDepth; //Field offset: 0x38

				public NRPInfo() { }

			}

			internal class ResourceIdLists : ResourceLists<Int32>
			{

				public ResourceIdLists() { }

			}

			public string name; //Field offset: 0x0
			public RenderGraphPassType type; //Field offset: 0x8
			public ResourceIdLists resourceReadLists; //Field offset: 0x10
			public ResourceIdLists resourceWriteLists; //Field offset: 0x18
			public bool culled; //Field offset: 0x20
			public bool async; //Field offset: 0x21
			public int nativeSubPassIndex; //Field offset: 0x24
			public int syncToPassIndex; //Field offset: 0x28
			public int syncFromPassIndex; //Field offset: 0x2C
			public bool generateDebugData; //Field offset: 0x30
			[SerializeReference]
			public NRPInfo nrpInfo; //Field offset: 0x38
			public PassScriptInfo scriptInfo; //Field offset: 0x40

		}

		internal struct PassScriptInfo
		{
			public string filePath; //Field offset: 0x0
			public int line; //Field offset: 0x8

		}

		[DebuggerDisplay("ResourceDebug: {name} [{creationPassIndex}:{releasePassIndex}]")]
		internal struct ResourceData
		{
			public string name; //Field offset: 0x0
			public bool imported; //Field offset: 0x8
			public int creationPassIndex; //Field offset: 0xC
			public int releasePassIndex; //Field offset: 0x10
			public List<Int32> consumerList; //Field offset: 0x18
			public List<Int32> producerList; //Field offset: 0x20
			public bool memoryless; //Field offset: 0x28
			[SerializeReference]
			public TextureResourceData textureData; //Field offset: 0x30
			[SerializeReference]
			public BufferResourceData bufferData; //Field offset: 0x38

		}

		internal class ResourceDataLists : ResourceLists<ResourceData>
		{

			public ResourceDataLists() { }

		}

		[DefaultMember("Item")]
		internal class ResourceLists
		{
			[SerializeField]
			private List<T> m_Textures; //Field offset: 0x0
			[SerializeField]
			private List<T> m_Buffers; //Field offset: 0x0
			[SerializeField]
			private List<T> m_AccelerationStructures; //Field offset: 0x0

			public List<T> Item
			{
				 get { } //Length: 123
				 set { } //Length: 397
			}

			public ResourceLists`1() { }

			public void Clear() { }

			public List<T> get_Item(int index) { }

			public void set_Item(int index, List<T> value) { }

		}

		internal class SerializableNativePassAttachment
		{
			public RenderBufferLoadAction loadAction; //Field offset: 0x10
			public RenderBufferStoreAction storeAction; //Field offset: 0x14
			public bool memoryless; //Field offset: 0x18
			public int mipLevel; //Field offset: 0x1C
			public int depthSlice; //Field offset: 0x20

			public SerializableNativePassAttachment(NativePassAttachment att) { }

		}

		internal class TextureResourceData
		{
			public int width; //Field offset: 0x10
			public int height; //Field offset: 0x14
			public int depth; //Field offset: 0x18
			public bool bindMS; //Field offset: 0x1C
			public int samples; //Field offset: 0x20
			public GraphicsFormat format; //Field offset: 0x24
			public bool clearBuffer; //Field offset: 0x28

			public TextureResourceData() { }

		}

		public string executionName; //Field offset: 0x10
		public bool valid; //Field offset: 0x18
		public int graphHash; //Field offset: 0x1C
		public bool isNRPCompiler; //Field offset: 0x20
		public List<PassData> passList; //Field offset: 0x28
		public ResourceDataLists resourceLists; //Field offset: 0x30

		public DebugData(string executionName) { }

		public void Clear() { }

	}

	public static class DebugDataSerialization
	{

		public static DebugData FromJson(string json) { }

		public static string ToJson(DebugData debugData) { }

	}

	public class DebugExecutionItem
	{
		[CompilerGenerated]
		private readonly EntityId <id>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <name>k__BackingField; //Field offset: 0x18

		public EntityId id
		{
			[CompilerGenerated]
			 get { } //Length: 95
		}

		public string name
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public DebugExecutionItem(EntityId id, string name) { }

		[CompilerGenerated]
		public EntityId get_id() { }

		[CompilerGenerated]
		public string get_name() { }

	}

	public interface ICompiledGraph
	{

		public void Clear() { }

	}

	public sealed class OnExecutionRegisteredDelegate : MulticastDelegate
	{

		public OnExecutionRegisteredDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string graphName, EntityId executionId, string executionName, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string graphName, EntityId executionId, string executionName) { }

	}

	public sealed class OnGraphRegisteredDelegate : MulticastDelegate
	{

		public OnGraphRegisteredDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string graphName, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string graphName) { }

	}

	private class ProfilingScopePassData
	{
		public ProfilingSampler sampler; //Field offset: 0x10

		public ProfilingScopePassData() { }

	}

	public static class RenderGraphExceptionMessages
	{
		internal static bool enableCaller; //Field offset: 0x0
		internal const string k_MoreThanOneTextureForFragInputIndex = "You can only bind a single texture to a fragment input index. Verify your indexes are correct."; //Field offset: 0x0
		internal const string k_MoreThanOneTextureRandomWriteInputIndex = "You can only bind a single texture to a random write input index. Verify your indexes are correct."; //Field offset: 0x0
		internal const string k_MultipleDepthTextures = "You can only set a single depth texture per pass."; //Field offset: 0x0
		internal const string k_LoadingMemorylessResource = "This pass is loading a resource marked as memoryless."; //Field offset: 0x0
		internal const string k_ResolvignMemorylessResource = "This pass is storing or resolving a resource marked as memoryless"; //Field offset: 0x0
		internal const string k_RenderPassIsEmpty = "Empty render pass"; //Field offset: 0x0
		internal const string k_RenderPassHasInvalidProperties = "Invalid render pass properties. One or more properties are zero."; //Field offset: 0x0
		internal const string k_MoreThanOneResourceForMRTIndex = "You can only bind a single texture to a single index in a multiple render texture (MRT). Verify your indexes are correct."; //Field offset: 0x0
		internal const string k_ShadingRateImageAttachmentDoesNotMatch = "Low level rendergraph error: Shading rate image attachment in renderpass does not match."; //Field offset: 0x0
		internal const string k_MultisampledShaderResolveInvalidAttachmentSetup = "Low level rendergraph error: last subpass with shader resolve must have one color attachment."; //Field offset: 0x0
		internal const string k_MultisampledShaderResolveInputAttachmentNotMemoryless = "Low level rendergraph error: last subpass with shader resolve must have all input attachments as memoryless attachments."; //Field offset: 0x0
		internal const string k_InvalidMRTSetup = "Multiple render texture (MRT) setup is invalid. Some indices are not used."; //Field offset: 0x0
		internal const string k_NoDepthBufferMRT = "Setting multiple render textures (MRTs) without a depth buffer is not supported."; //Field offset: 0x0
		internal const string k_InvalidDepthAndColorTargets = "Neither depth nor color render targets are correctly set up."; //Field offset: 0x0
		internal const string k_InvalidResourceType = "Invalid resource type, expected texture or buffer"; //Field offset: 0x0
		internal const string k_NoRenderFunction = "RenderPass was not provided with an execute function."; //Field offset: 0x0
		internal const string k_AttachmentsDoNotMatch = "Low level rendergraph error: Attachments in renderpass do not match."; //Field offset: 0x0
		internal const string k_ReadWriteTransient = "This pass is reading or writing a transient resource. Transient resources are always assumed to be both read and written using 'AccessFlags.ReadWrite'."; //Field offset: 0x0
		internal const string k_InvalidResource = "Using an invalid resource. Invalid resources can be resources leftover from a previous execution."; //Field offset: 0x0
		internal const string k_SetRenderAttachmentOnGlobalTexture = "SetRenderAttachment is called on a texture that is currently bound to a global texture slot. Shaders might be using the texture using samplers. Make sure textures are not set as globals when using them as fragment attachments."; //Field offset: 0x0
		internal const string k_RenderGraphExecutionError = "Render Graph Execution error"; //Field offset: 0x0
		private const string k_ErrorDefaultMessage = "Invalid render graph state, impossible to log the exception."; //Field offset: 0x0
		internal const string k_NonTextureAsAttachmentError = "Only textures can be used as a fragment attachment."; //Field offset: 0x0
		internal const string k_OneResourceTwoVersionsError = "A pass is using SetAttachment or UseTexture on two versions of the same resource. Make sure you only access the latest version."; //Field offset: 0x0
		internal const string k_UseTextureRandWriteTwoVersionsError = "A pass is using UseTextureRandomWrite on two versions of the same resource.  Make sure you only access the latest version."; //Field offset: 0x0
		internal const string k_InvalidGetRenderTargetInfoResultsError = "GetRenderTargetInfo returned invalid results. Check that the width, height, and number of MSAA samples is not 0."; //Field offset: 0x0
		internal const string k_CannotDetermineSubPassFlagNoDepth = "SubPassFlag for merging cannot be determined if native pass doesn't have a depth attachment. Make sure your pass has a depth attachment."; //Field offset: 0x0
		internal const string k_BeginNoActivePass = "Compiler error: Pass is marked as beginning a native sub pass but no pass is currently active."; //Field offset: 0x0
		internal const string k_AddingOlderAttachmentVersion = "The pass adds an older version while a higher version is already registered with the pass. Make sure you only access the latest version."; //Field offset: 0x0
		internal const string k_NonIncrementalDestructionCall = "Something went wrong when compiling the graph. The Destruction lists must be set-up incrementally for all passes, AddLastUse is called in an arbitrary non-incremental way."; //Field offset: 0x0
		internal const string k_UndisposedBuilderPreviousPass = "Finish building the previous pass first by disposing of the pass builder object before adding a new pass. You can manually dispose of the builder with 'builder.Dispose()'."; //Field offset: 0x0
		internal const string k_WriteToVersionedResource = "The pass writes to a versioned resource handle. You can only write to unversioned resource handles to avoid branches in the resource history."; //Field offset: 0x0
		internal const string k_WriteToResourceTwice = "The pass writes to a resource twice. You can only write the same resource once within a pass."; //Field offset: 0x0
		internal const string k_TextureAlreadyBeingUsedThroughSetAttachment = "UseTexture is called on a texture that is already used through SetRenderAttachment. Check your code and make sure the texture is only used once."; //Field offset: 0x0
		internal const string k_SetRenderAttachmentTextureAlreadyUsed = "SetRenderAttachment is called on a texture that is already used through UseTexture/SetRenderAttachment. Check your code and make sure the texture is only used once."; //Field offset: 0x0
		internal const string k_SetRenderAttachmentOnDepthTexture = "SetRenderAttachment is called on a texture that has a depth format. Use a texture with a color format instead, or call SetRenderDepthAttachment."; //Field offset: 0x0
		internal const string k_NonIncrementalCreationCall = "Something went wrong when compiling the graph. The Creation lists must be set-up incrementally for all passes, but AddFirstUse is called in an arbitrary non-incremental way."; //Field offset: 0x0
		internal const string k_NoActivePassForSubpass = "Compiler error: Generated a subpass pass but no pass is currently active."; //Field offset: 0x0
		private static readonly Dictionary<RenderGraphState, String> m_RenderGraphStateMessages; //Field offset: 0x8

		private static RenderGraphExceptionMessages() { }

		internal static string GetExceptionMessage(RenderGraphState state) { }

		private static string GetHigherCaller() { }

		internal static string IncompatibleTextureUVOrigin(TextureUVOriginSelection origin, string attachmentType, string attachmentName, RenderGraphResourceType attachmentResourceType, int attachmentResourceIndex, TextureUVOriginSelection attachmentOrigin) { }

		internal static string IncompatibleTextureUVOriginStore(string firstAttachmentName, TextureUVOriginSelection firstAttachmentOrigin, string secondAttachmentName, TextureUVOriginSelection secondAttachmentOrigin) { }

		internal static string IncompatibleTextureUVOriginUseTexture(TextureUVOriginSelection origin) { }

		internal static string MismatchInDimensions(string name, int fragWidth, int fragHeight, int fragVolumeDepth, ResourceUnversionedData resInfo) { }

		internal static string MismatchInMSAASamlpes(string name, int expectedSamples, int actualSamples) { }

		internal static string NoGlobalTextureAtPropertyID(int propertyId) { }

		internal static string UseDepthWithColorFormat(GraphicsFormat colorFormat) { }

		internal static string UseTransientTextureInWrongPass(int transientIndex) { }

		internal static string UsingLegacyRenderGraph(string passName) { }

	}

	public static readonly int kMaxMRTCount; //Field offset: 0x0
	private const string k_BeginProfilingSamplerPassName = "BeginProfile"; //Field offset: 0x0
	private const string k_EndProfilingSamplerPassName = "EndProfile"; //Field offset: 0x0
	internal static Nullable<Boolean> s_EnableCompilationCachingForTests; //Field offset: 0x4
	private static Dictionary<RenderGraph, List`1<DebugExecutionItem>> s_RegisteredExecutions; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <enableValidityChecks>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static OnGraphRegisteredDelegate onGraphRegistered; //Field offset: 0x18
	[CompilerGenerated]
	private static OnGraphRegisteredDelegate onGraphUnregistered; //Field offset: 0x20
	[CompilerGenerated]
	private static OnExecutionRegisteredDelegate onExecutionRegistered; //Field offset: 0x28
	private static bool s_DebugSessionWasActive; //Field offset: 0x30
	private NativePassCompiler nativeCompiler; //Field offset: 0x10
	[CompilerGenerated]
	private bool <nativeRenderPassesEnabled>k__BackingField; //Field offset: 0x18
	internal RenderGraphResourceRegistry m_Resources; //Field offset: 0x20
	private RenderGraphObjectPool m_RenderGraphPool; //Field offset: 0x28
	private RenderGraphBuilders m_builderInstance; //Field offset: 0x30
	internal List<RenderGraphPass> m_RenderPasses; //Field offset: 0x38
	private List<RendererListHandle> m_RendererLists; //Field offset: 0x40
	private RenderGraphDebugParams m_DebugParameters; //Field offset: 0x48
	private RenderGraphLogger m_FrameInformationLogger; //Field offset: 0x50
	private RenderGraphDefaultResources m_DefaultResources; //Field offset: 0x58
	private Dictionary<Int32, ProfilingSampler> m_DefaultProfilingSamplers; //Field offset: 0x60
	private InternalRenderGraphContext m_RenderGraphContext; //Field offset: 0x68
	private CommandBuffer m_PreviousCommandBuffer; //Field offset: 0x70
	private List<Int32>[] m_ImmediateModeResourceList; //Field offset: 0x78
	private RenderGraphCompilationCache m_CompilationCache; //Field offset: 0x80
	private RenderTargetIdentifier[][] m_TempMRTArrays; //Field offset: 0x88
	private Stack<Int32> m_CullingStack; //Field offset: 0x90
	private EntityId m_CurrentExecutionId; //Field offset: 0x98
	private bool m_CurrentExecutionCanGenerateDebugData; //Field offset: 0x9C
	private int m_ExecutionCount; //Field offset: 0xA0
	private int m_CurrentFrameIndex; //Field offset: 0xA4
	private int m_CurrentImmediatePassIndex; //Field offset: 0xA8
	private bool m_ExecutionExceptionWasRaised; //Field offset: 0xAC
	private bool m_RendererListCulling; //Field offset: 0xAD
	private bool m_EnableCompilationCaching; //Field offset: 0xAE
	private CompiledGraph m_DefaultCompiledGraph; //Field offset: 0xB0
	private CompiledGraph m_CurrentCompiledGraph; //Field offset: 0xB8
	private RenderGraphState m_RenderGraphState; //Field offset: 0xC0
	private RenderTextureUVOriginStrategy m_renderTextureUVOriginStrategy; //Field offset: 0xC4
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0xC8
	private Dictionary<Int32, TextureHandle> registeredGlobals; //Field offset: 0xD0

	internal static event OnExecutionRegisteredDelegate onExecutionRegistered
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event OnGraphRegisteredDelegate onGraphRegistered
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event OnGraphRegisteredDelegate onGraphUnregistered
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal bool areAnySettingsActive
	{
		internal get { } //Length: 70
	}

	internal RenderGraphDebugParams debugParams
	{
		internal get { } //Length: 5
	}

	public RenderGraphDefaultResources defaultResources
	{
		 get { } //Length: 5
	}

	internal static bool enableValidityChecks
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	internal static bool hasAnyRenderGraphWithNativeRenderPassesEnabled
	{
		internal get { } //Length: 441
	}

	public static bool isRenderGraphViewerActive
	{
		 get { } //Length: 64
	}

	public private string name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool nativeRenderPassesEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal RenderGraphState RenderGraphState
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	public internal RenderTextureUVOriginStrategy renderTextureUVOriginStrategy
	{
		 get { } //Length: 7
		internal set { } //Length: 7
	}

	private static RenderGraph() { }

	public RenderGraph(string name = "RenderGraph") { }

	[CompilerGenerated]
	internal static void add_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void add_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void add_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, string file = "", int line = 0) { }

	public IComputeRenderGraphBuilder AddComputePass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void AddPassDebugMetadata(RenderGraphPass renderPass, string file, int line) { }

	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	public IRasterRenderGraphBuilder AddRasterRenderPass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Obsolete("AddRenderPass() is deprecated, use AddRasterRenderPass/AddComputePass/AddUnsafePass() instead.")]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, string file = "", int line = 0) { }

	[Obsolete("AddRenderPass() is deprecated, use AddRasterRenderPass/AddComputePass/AddUnsafePass() instead.")]
	public RenderGraphBuilder AddRenderPass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, ProfilingSampler sampler, string file = "", int line = 0) { }

	public IUnsafeRenderGraphBuilder AddUnsafePass(string passName, out PassData passData, string file = "", int line = 0) { }

	internal ValueCollection<Int32, TextureHandle> AllGlobals() { }

	private void AllocateCulledPassResources(ref CompiledPassInfo passInfo) { }

	private bool AreRendererListsEmpty(List<RendererListHandle> rendererLists) { }

	public void BeginProfilingSampler(ProfilingSampler sampler, string file = "", int line = 0) { }

	public void BeginRecording(in RenderGraphParameters parameters) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenActive() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenExecuting() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenIdle() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordingGraph() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordingPass() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsedWhenRecordPassOrExecute() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckNotUsingNativeRenderPassCompiler() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void CheckUsingNativeRenderPassCompiler() { }

	public void Cleanup() { }

	internal void CleanupResourcesAndGraph() { }

	private void ClearCacheIfNewActiveDebugSession() { }

	private void ClearCompiledGraph(CompiledGraph compiledGraph, bool useCompilationCaching) { }

	internal void ClearCurrentCompiledGraph() { }

	internal void ClearGlobalBindings() { }

	private void ClearRenderPasses() { }

	internal NativePassCompiler CompileNativeRenderGraph(int graphHash) { }

	private CompiledPassInfo CompilePassImmediatly(RenderGraphPass pass) { }

	internal void CompileRenderGraph(int graphHash) { }

	internal int ComputeGraphHash() { }

	private void CountReferences() { }

	public BufferHandle CreateBuffer(in BufferHandle graphicsBuffer) { }

	public BufferHandle CreateBuffer(in BufferDesc desc) { }

	public RendererListHandle CreateGizmoRendererList(in Camera camera, in GizmoSubset gizmoSubset) { }

	public RendererListHandle CreateRendererList(in RendererListParams desc) { }

	public RendererListHandle CreateRendererList(in RendererListDesc desc) { }

	private void CreateRendererLists() { }

	public RendererListHandle CreateShadowRendererList(ref ShadowDrawingSettings shadowDrawingSettings) { }

	[Obsolete("CreateSharedTexture() and shared texture workflow are deprecated, use ImportTexture() workflow instead.")]
	public TextureHandle CreateSharedTexture(in TextureDesc desc, bool explicitRelease = false) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrix, Matrix4x4 viewMatrix) { }

	public RendererListHandle CreateSkyboxRendererList(in Camera camera, Matrix4x4 projectionMatrixL, Matrix4x4 viewMatrixL, Matrix4x4 projectionMatrixR, Matrix4x4 viewMatrixR) { }

	public TextureHandle CreateTexture(in TextureDesc desc) { }

	public TextureHandle CreateTexture(TextureHandle texture, string name, bool clear = false) { }

	public TextureHandle CreateTexture(TextureHandle texture) { }

	public void CreateTextureIfInvalid(in TextureDesc desc, ref TextureHandle texture) { }

	public RendererListHandle CreateUIOverlayRendererList(in Camera camera) { }

	public RendererListHandle CreateUIOverlayRendererList(in Camera camera, in UISubset uiSubset) { }

	public RendererListHandle CreateWireOverlayRendererList(in Camera camera) { }

	private void CullRendererLists() { }

	private void CullUnusedPasses() { }

	public void EndFrame() { }

	public void EndProfilingSampler(ProfilingSampler sampler, string file = "", int line = 0) { }

	public void EndRecordingAndExecute() { }

	internal void Execute() { }

	private void ExecuteCompiledPass(ref CompiledPassInfo passInfo) { }

	private void ExecuteNativeRenderGraph() { }

	private void ExecutePassImmediately(RenderGraphPass pass) { }

	private void ExecuteRenderGraph() { }

	private int FindTextureProducer(int consumerPass, in CompiledResourceInfo info, out int index) { }

	private void GenerateCompilerDebugData(ref DebugData debugData) { }

	private void GenerateDebugData(int graphHash) { }

	internal bool get_areAnySettingsActive() { }

	internal RenderGraphDebugParams get_debugParams() { }

	public RenderGraphDefaultResources get_defaultResources() { }

	[CompilerGenerated]
	internal static bool get_enableValidityChecks() { }

	internal static bool get_hasAnyRenderGraphWithNativeRenderPassesEnabled() { }

	public static bool get_isRenderGraphViewerActive() { }

	[CompilerGenerated]
	public string get_name() { }

	[CompilerGenerated]
	public bool get_nativeRenderPassesEnabled() { }

	internal RenderGraphState get_RenderGraphState() { }

	public RenderTextureUVOriginStrategy get_renderTextureUVOriginStrategy() { }

	public BufferDesc GetBufferDesc(in BufferHandle graphicsBuffer) { }

	internal DynamicArray<CompiledPassInfo> GetCompiledPassInfos() { }

	private ProfilingSampler GetDefaultProfilingSampler(string name) { }

	private static string GetExecutionNameAllocates(EntityId entityId) { }

	private int GetFirstValidConsumerIndex(int passIndex, in CompiledResourceInfo info) { }

	private int GetFirstValidWriteIndex(in CompiledResourceInfo info) { }

	internal TextureHandle GetGlobal(int globalPropertyId) { }

	internal bool GetImportedFallback(TextureDesc desc, out TextureHandle fallback) { }

	private int GetLatestProducerIndex(int passIndex, in CompiledResourceInfo info) { }

	private int GetLatestValidReadIndex(in CompiledResourceInfo info) { }

	private int GetLatestValidWriteIndex(in CompiledResourceInfo info) { }

	internal static Dictionary<RenderGraph, List`1<DebugExecutionItem>> GetRegisteredExecutions() { }

	public static List<RenderGraph> GetRegisteredRenderGraphs() { }

	public RenderTargetInfo GetRenderTargetInfo(TextureHandle texture) { }

	public TextureDesc GetTextureDesc(in TextureHandle texture) { }

	internal List<Widget> GetWidgetList() { }

	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	public TextureHandle ImportBackbuffer(RenderTargetIdentifier rt) { }

	[Obsolete("ImportBuffer with forceRelease parameter is deprecated. Use ImportBuffer without it instead. #from(6000.3)")]
	public BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer, bool forceRelease = false) { }

	public BufferHandle ImportBuffer(GraphicsBuffer graphicsBuffer) { }

	public RayTracingAccelerationStructureHandle ImportRayTracingAccelerationStructure(in RayTracingAccelerationStructure accelStruct, string name = null) { }

	public TextureHandle ImportShadingRateImageTexture(RTHandle rt) { }

	public TextureHandle ImportTexture(RTHandle rt) { }

	public TextureHandle ImportTexture(RTHandle rt, ImportResourceParams importParams) { }

	public TextureHandle ImportTexture(RTHandle rt, RenderTargetInfo info, ImportResourceParams importParams = null) { }

	internal TextureHandle ImportTexture(RTHandle rt, bool isBuiltin) { }

	private void InvalidateContext() { }

	internal bool IsGlobal(int globalPropertyId) { }

	private void LogCulledPasses() { }

	private void LogFrameInformation() { }

	private void LogRendererListsCreation() { }

	private void LogRenderPassBegin(in CompiledPassInfo passInfo) { }

	internal void OnPassAdded(RenderGraphPass pass) { }

	private void PostRenderPassExecute(ref CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	private void PreRenderPassExecute(in CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	private void PreRenderPassSetRenderTargets(in CompiledPassInfo passInfo, RenderGraphPass pass, InternalRenderGraphContext rgContext) { }

	[Obsolete("RefreshSharedTextureDesc() and shared texture workflow are deprecated, use ImportTexture() workflow instead.")]
	public void RefreshSharedTextureDesc(TextureHandle handle, in TextureDesc desc) { }

	public void RegisterDebug(Panel panel = null) { }

	private void RegisterGraph() { }

	private void ReleaseImmediateModeResources() { }

	[Obsolete("ReleaseSharedTexture() and shared texture workflow are deprecated, use ImportTexture() workflow instead.")]
	public void ReleaseSharedTexture(TextureHandle texture) { }

	[CompilerGenerated]
	internal static void remove_onExecutionRegistered(OnExecutionRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void remove_onGraphRegistered(OnGraphRegisteredDelegate value) { }

	[CompilerGenerated]
	internal static void remove_onGraphUnregistered(OnGraphRegisteredDelegate value) { }

	public bool ResetGraphAndLogException(Exception e) { }

	[CompilerGenerated]
	private static void set_enableValidityChecks(bool value) { }

	[CompilerGenerated]
	private void set_name(string value) { }

	[CompilerGenerated]
	public void set_nativeRenderPassesEnabled(bool value) { }

	internal void set_RenderGraphState(RenderGraphState value) { }

	internal void set_renderTextureUVOriginStrategy(RenderTextureUVOriginStrategy value) { }

	internal void SetGlobal(in TextureHandle h, int globalPropertyId) { }

	internal void SetIntraFrameMemoryAliasing(bool enabled) { }

	private void TryCullPassAtIndex(int passIndex) { }

	public void UnRegisterDebug() { }

	private void UnregisterGraph() { }

	private void UpdateAllSharedResourceLastFrameIndex() { }

	private bool UpdateCurrentCompiledGraph(int graphHash, bool forceNoCaching = false) { }

	private void UpdateImportedResourceLifeTime(ref ResourceData data, List<Int32> passList) { }

	private void UpdatePassSynchronization(ref CompiledPassInfo currentPassInfo, ref CompiledPassInfo producerPassInfo, int currentPassIndex, int lastProducer, ref int intLastSyncIndex) { }

	private void UpdateResourceAllocationAndSynchronization() { }

	private void UpdateResourceSynchronization(ref int lastGraphicsPipeSync, ref int lastComputePipeSync, int currentPassIndex, in CompiledResourceInfo resource) { }

}

