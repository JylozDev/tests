//Type is in global namespace

[DisallowMultipleRendererFeature("On Tile Post Processing (Untethered XR)")]
public class OnTilePostProcessFeature : ScriptableRendererFeature
{
	[HideInInspector]
	[SerializeField]
	private PostProcessData m_PostProcessData; //Field offset: 0x20
	private Shader m_UberPostShader; //Field offset: 0x28
	private RenderPassEvent postProcessingEvent; //Field offset: 0x30
	private Material m_OnTilePostProcessMaterial; //Field offset: 0x38
	private ColorGradingLutPass m_ColorGradingLutPass; //Field offset: 0x40
	private OnTilePostProcessPass m_OnTilePostProcessPass; //Field offset: 0x48

	public OnTilePostProcessFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	private bool IsRuntimePlatformUntetheredXR() { }

	private bool TryLoadResources() { }

}

