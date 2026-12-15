namespace UnityEngine.Rendering.Universal;

internal class CapturePass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<UnsafePassData, UnsafeGraphContext> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__2_0(UnsafePassData data, UnsafeGraphContext unsafeContext) { }

	}

	private class UnsafePassData
	{
		internal TextureHandle source; //Field offset: 0x10
		public IEnumerator<Action`2<RenderTargetIdentifier, CommandBuffer>> captureActions; //Field offset: 0x20

		public UnsafePassData() { }

	}


	public CapturePass(RenderPassEvent evt) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

