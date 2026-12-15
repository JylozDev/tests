namespace Utils.LightProbesManager;

public class LightProbesManagerRenderFeature : ScriptableRendererFeature
{
	private static int _actualBufferWasSetForFrame; //Field offset: 0x0
	private LightProbesManagerRenderPass _pass; //Field offset: 0x20

	public LightProbesManagerRenderFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetBufferSet() { }

	public static void SetActualBufferForCurrentFrame() { }

}

