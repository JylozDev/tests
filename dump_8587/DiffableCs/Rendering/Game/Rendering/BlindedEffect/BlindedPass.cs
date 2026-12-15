namespace Game.Rendering.BlindedEffect;

public class BlindedPass : ScriptableRenderPass
{
	private static readonly int _explosionMask; //Field offset: 0x0
	private static readonly int _blindedParams0; //Field offset: 0x4
	private static readonly int _blindedParams1; //Field offset: 0x8
	private static readonly int _blindedParams2; //Field offset: 0xC
	private static readonly int _fullBlindedColor; //Field offset: 0x10
	private static readonly int _burnColor; //Field offset: 0x14
	private static readonly int _isBlindedSeveralTimes; //Field offset: 0x18
	private static readonly int _flashExplosionNormalizedScreenUVSnapshot; //Field offset: 0x1C
	private readonly BlindingSettings _settings; //Field offset: 0x60
	private readonly Material _blindedMaterial; //Field offset: 0x68

	private static BlindedPass() { }

	internal BlindedPass(BlindingSettings settings, Material blinding) { }

	private void BlitBackIfNeeded(RenderGraph renderGraph, UniversalResourceData resourceData, TextureHandle blindedResult, TextureHandle cameraTargetAttachment) { }

	public virtual void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

