namespace Utils.LightProbesManager;

public class LightProbesManagerRenderPass : ScriptableRenderPass, IDisposable
{
	private class PassData
	{
		public BufferHandle Buffer; //Field offset: 0x10

		public PassData() { }

	}

	private readonly GraphicsBuffer _dummyLightAndOcclusionProbesDataGraphicsBuffer; //Field offset: 0x60

	public LightProbesManagerRenderPass() { }

	public override void Dispose() { }

	private static void ExecutePass(PassData data, UnsafeGraphContext context) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

