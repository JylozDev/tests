namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRenderPass : IRenderGraphRecorder
{
	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public static RTHandle k_CameraTarget; //Field offset: 0x0
	[CompilerGenerated]
	private RenderPassEvent <renderPassEvent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <requiresIntermediateTexture>k__BackingField; //Field offset: 0x14
	private ProfilingSampler m_ProfingSampler; //Field offset: 0x18
	private string m_PassName; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isBlitRenderPass>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <renderPassQueueIndex>k__BackingField; //Field offset: 0x2C
	internal NativeArray<Int32> m_ColorAttachmentIndices; //Field offset: 0x30
	internal NativeArray<Int32> m_InputAttachmentIndices; //Field offset: 0x40
	[CompilerGenerated]
	private GraphicsFormat[] <renderTargetFormat>k__BackingField; //Field offset: 0x50
	private ScriptableRenderPassInput m_Input; //Field offset: 0x58

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public Color clearColor
	{
		 get { } //Length: 10
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public ClearFlag clearFlag
	{
		 get { } //Length: 3
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RTHandle colorAttachmentHandle
	{
		 get { } //Length: 3
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RTHandle[] colorAttachmentHandles
	{
		 get { } //Length: 3
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RenderBufferStoreAction[] colorStoreActions
	{
		 get { } //Length: 3
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RTHandle depthAttachmentHandle
	{
		 get { } //Length: 3
	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public RenderBufferStoreAction depthStoreAction
	{
		 get { } //Length: 3
	}

	public ScriptableRenderPassInput input
	{
		 get { } //Length: 4
	}

	internal bool isBlitRenderPass
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	protected private string passName
	{
		private get { } //Length: 5
	}

	protected private ProfilingSampler profilingSampler
	{
		private get { } //Length: 3
		private set { } //Length: 108
	}

	public RenderPassEvent renderPassEvent
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal int renderPassQueueIndex
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal GraphicsFormat[] renderTargetFormat
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public bool requiresIntermediateTexture
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ScriptableRenderPass() { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void Blit(CommandBuffer cmd, ref RenderingData data, RTHandle source, Material material, int passIndex = 0) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void Blit(CommandBuffer cmd, ref RenderingData data, Material material, int passIndex = 0) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void Blit(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material = null, int passIndex = 0) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureClear(ClearFlag clearFlag, Color clearColor) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureColorStoreAction(RenderBufferStoreAction storeAction, uint attachmentIndex = 0) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureColorStoreActions(RenderBufferStoreAction[] storeActions) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureDepthStoreAction(RenderBufferStoreAction storeAction) { }

	public void ConfigureInput(ScriptableRenderPassInput passInput) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureTarget(RTHandle colorAttachment, RTHandle depthAttachment) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureTarget(RTHandle[] colorAttachments, RTHandle depthAttachment) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureTarget(RTHandle colorAttachment) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ConfigureTarget(RTHandle[] colorAttachments) { }

	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, UniversalRenderingData renderingData, UniversalCameraData cameraData, UniversalLightData lightData, SortingCriteria sortingCriteria) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void FrameCleanup(CommandBuffer cmd) { }

	public Color get_clearColor() { }

	public ClearFlag get_clearFlag() { }

	public RTHandle get_colorAttachmentHandle() { }

	public RTHandle[] get_colorAttachmentHandles() { }

	public RenderBufferStoreAction[] get_colorStoreActions() { }

	public RTHandle get_depthAttachmentHandle() { }

	public RenderBufferStoreAction get_depthStoreAction() { }

	public ScriptableRenderPassInput get_input() { }

	[CompilerGenerated]
	internal bool get_isBlitRenderPass() { }

	protected private string get_passName() { }

	protected private ProfilingSampler get_profilingSampler() { }

	[CompilerGenerated]
	public RenderPassEvent get_renderPassEvent() { }

	[CompilerGenerated]
	internal int get_renderPassQueueIndex() { }

	[CompilerGenerated]
	internal GraphicsFormat[] get_renderTargetFormat() { }

	[CompilerGenerated]
	public bool get_requiresIntermediateTexture() { }

	internal static DebugHandler GetActiveDebugHandler(UniversalCameraData cameraData) { }

	internal static int GetRenderPassEventRange(RenderPassEvent renderPassEvent) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public override void OnFinishCameraStackRendering(CommandBuffer cmd) { }

	public static bool op_GreaterThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	public static bool op_LessThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public void ResetTarget() { }

	[CompilerGenerated]
	internal void set_isBlitRenderPass(bool value) { }

	protected private void set_profilingSampler(ProfilingSampler value) { }

	[CompilerGenerated]
	public void set_renderPassEvent(RenderPassEvent value) { }

	[CompilerGenerated]
	internal void set_renderPassQueueIndex(int value) { }

	[CompilerGenerated]
	internal void set_renderTargetFormat(GraphicsFormat[] value) { }

	[CompilerGenerated]
	public void set_requiresIntermediateTexture(bool value) { }

}

