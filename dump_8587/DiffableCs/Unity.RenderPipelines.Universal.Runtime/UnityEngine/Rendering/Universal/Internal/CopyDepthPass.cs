namespace UnityEngine.Rendering.Universal.Internal;

public class CopyDepthPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__28_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal UniversalCameraData cameraData; //Field offset: 0x30
		internal Material copyDepthMaterial; //Field offset: 0x38
		internal int msaaSamples; //Field offset: 0x40
		internal bool copyResolvedDepth; //Field offset: 0x44
		internal bool copyToDepth; //Field offset: 0x45
		internal bool isDstBackbuffer; //Field offset: 0x46

		public PassData() { }

	}

	private static class ShaderConstants
	{
		public static readonly int _CameraDepthAttachment; //Field offset: 0x0
		public static readonly int _CameraDepthTexture; //Field offset: 0x4
		public static readonly int _ZWriteShaderHandle; //Field offset: 0x8

		private static ShaderConstants() { }

	}

	[CompilerGenerated]
	private int <MsaaSamples>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <CopyToDepth>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private bool <CopyToDepthXR>k__BackingField; //Field offset: 0x65
	[CompilerGenerated]
	private bool <CopyToBackbuffer>k__BackingField; //Field offset: 0x66
	private Material m_CopyDepthMaterial; //Field offset: 0x68
	internal bool m_CopyResolvedDepth; //Field offset: 0x70

	internal bool CopyToBackbuffer
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal bool CopyToDepth
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal bool CopyToDepthXR
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	internal int MsaaSamples
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public CopyDepthPass(RenderPassEvent evt, Shader copyDepthShader, bool shouldClear = false, bool copyToDepth = false, bool copyResolvedDepth = false, string customPassName = null) { }

	public void Dispose() { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RTHandle source, bool yflip) { }

	[CompilerGenerated]
	internal bool get_CopyToBackbuffer() { }

	[CompilerGenerated]
	internal bool get_CopyToDepth() { }

	[CompilerGenerated]
	internal bool get_CopyToDepthXR() { }

	[CompilerGenerated]
	internal int get_MsaaSamples() { }

	public virtual void OnCameraCleanup(CommandBuffer cmd) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { }

	public void Render(RenderGraph renderGraph, ContextContainer frameData, TextureHandle destination, TextureHandle source, bool bindAsCameraDepth = false, string passName = "Copy Depth") { }

	public void Render(RenderGraph renderGraph, TextureHandle destination, TextureHandle source, UniversalResourceData resourceData, UniversalCameraData cameraData, bool bindAsCameraDepth = false, string passName = "Copy Depth") { }

	[CompilerGenerated]
	internal void set_CopyToBackbuffer(bool value) { }

	[CompilerGenerated]
	internal void set_CopyToDepth(bool value) { }

	[CompilerGenerated]
	internal void set_CopyToDepthXR(bool value) { }

	[CompilerGenerated]
	internal void set_MsaaSamples(int value) { }

	public void Setup(RTHandle source, RTHandle destination) { }

}

