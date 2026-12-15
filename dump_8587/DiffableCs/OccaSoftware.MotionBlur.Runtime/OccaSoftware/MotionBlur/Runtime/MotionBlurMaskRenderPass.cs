namespace OccaSoftware.MotionBlur.Runtime;

internal class MotionBlurMaskRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__15_0(PassData data, RasterGraphContext context) { }

	}

	internal class PassData
	{
		public RendererListHandle RendererListHandle; //Field offset: 0x10

		public PassData() { }

	}

	private const string profilerTag = "[Motion Blur] Mask Pass"; //Field offset: 0x0
	private static readonly ShaderTagId[] shaderTagIds; //Field offset: 0x0
	private RTHandle motionBlurMask; //Field offset: 0x60
	private string motionBlurMaskTargetId; //Field offset: 0x68
	private BetterMotionBlur motionBlur; //Field offset: 0x70
	[CompilerGenerated]
	private TextureHandle <RenderGraphMaskTexture>k__BackingField; //Field offset: 0x78
	private RenderStateBlock renderStateBlock; //Field offset: 0x88

	internal RTHandle MaskTexture
	{
		internal get { } //Length: 5
	}

	internal TextureHandle RenderGraphMaskTexture
	{
		[CompilerGenerated]
		internal get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static MotionBlurMaskRenderPass() { }

	public MotionBlurMaskRenderPass() { }

	public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor) { }

	public void Dispose() { }

	[Obsolete]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	public void ExecutePass(CommandBuffer cmd, RTHandle source) { }

	internal RTHandle get_MaskTexture() { }

	[CompilerGenerated]
	internal TextureHandle get_RenderGraphMaskTexture() { }

	[Obsolete]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	[CompilerGenerated]
	private void set_RenderGraphMaskTexture(TextureHandle value) { }

	public void Setup(BetterMotionBlur motionBlur) { }

}

