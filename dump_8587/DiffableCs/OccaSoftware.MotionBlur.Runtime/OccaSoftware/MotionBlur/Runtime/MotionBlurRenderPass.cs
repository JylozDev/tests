namespace OccaSoftware.MotionBlur.Runtime;

internal class MotionBlurRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__16_0(PassData data, UnsafeGraphContext context) { }

	}

	private class PassData
	{
		internal MotionBlurRenderPass renderPass; //Field offset: 0x10
		internal TextureHandle source; //Field offset: 0x18
		internal TextureHandle motionVector; //Field offset: 0x28
		internal TextureHandle mask; //Field offset: 0x38
		internal bool hasMask; //Field offset: 0x48
		internal RenderTextureDescriptor rtDescriptor; //Field offset: 0x4C

		public PassData() { }

	}

	private const string motionBlurTargetId = "_MotionBlurTarget"; //Field offset: 0x0
	private const string profilerTag = "[Motion Blur] Render Pass"; //Field offset: 0x0
	private const string cmdBufferName = "[Motion Blur] Command Buffer"; //Field offset: 0x0
	private RTHandle motionBlurTarget; //Field offset: 0x60
	private readonly MotionBlurMaskRenderPass motionBlurMaskPass; //Field offset: 0x68
	private ComputeShader shader; //Field offset: 0x70
	private int targetKernel; //Field offset: 0x78
	private int groupsX; //Field offset: 0x7C
	private int groupsY; //Field offset: 0x80
	private BetterMotionBlur motionBlur; //Field offset: 0x88

	public MotionBlurRenderPass(MotionBlurMaskRenderPass motionBlurMaskPass) { }

	public RenderTextureDescriptor ConfigurePass(RenderTextureDescriptor cameraTextureDescriptor) { }

	public void Dispose() { }

	[Obsolete]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public void ExecutePass(CommandBuffer cmd, RTHandle source, Texture motionVector, RTHandle mask, RenderTextureDescriptor rtDescriptor) { }

	private int GetGroupCount(int textureDimension, uint groupSize) { }

	[Obsolete]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	public void SetShader(ComputeShader shader) { }

	public void Setup(BetterMotionBlur motionBlur) { }

}

