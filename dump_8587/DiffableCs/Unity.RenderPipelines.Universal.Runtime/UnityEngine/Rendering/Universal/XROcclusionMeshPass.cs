namespace UnityEngine.Rendering.Universal;

public class XROcclusionMeshPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public PassData passData; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <Render>b__0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal XRPass xr; //Field offset: 0x10
		internal bool isActiveTargetBackBuffer; //Field offset: 0x18
		internal bool shouldYFlip; //Field offset: 0x19
		internal TextureHandle cameraColorAttachment; //Field offset: 0x1C

		public PassData() { }

	}

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public bool m_IsActiveTargetBackBuffer; //Field offset: 0x60

	public XROcclusionMeshPass(RenderPassEvent evt) { }

	[Obsolete("This rendering path is for Compatibility Mode only which has been deprecated and hidden behind URP_COMPATIBILITY_MODE define. This will do nothing.")]
	public virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData data) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle cameraColorAttachment, in TextureHandle cameraDepthAttachment) { }

}

