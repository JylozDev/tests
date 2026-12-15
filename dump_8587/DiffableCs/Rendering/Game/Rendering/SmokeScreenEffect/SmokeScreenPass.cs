namespace Game.Rendering.SmokeScreenEffect;

public class SmokeScreenPass : ScriptableRenderPass
{
	private static readonly int _smokeColor; //Field offset: 0x0
	private static readonly int _smokeDensity; //Field offset: 0x4
	private readonly SmokeScreenSettings _settings; //Field offset: 0x60
	private readonly Material _smokeScreenMaterial; //Field offset: 0x68

	private static SmokeScreenPass() { }

	internal SmokeScreenPass(SmokeScreenSettings settings, Material smokeScreenMaterial) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

