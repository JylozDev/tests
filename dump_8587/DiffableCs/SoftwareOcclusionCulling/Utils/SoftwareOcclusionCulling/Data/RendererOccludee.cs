namespace Utils.SoftwareOcclusionCulling.Data;

public class RendererOccludee
{
	public Renderer[] Renderers; //Field offset: 0x10
	public ShadowCastingMode[] DefaultRendererShadowsMode; //Field offset: 0x18
	private bool _rendererStateInitialized; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x21
	private bool _isShadowVisible; //Field offset: 0x22

	public RendererOccludee(List<Renderer> renderers) { }

	private static ShadowCastingMode GetShadowsMode(bool isVisible, bool isVisibleShadow, ShadowCastingMode defaultShadowsMode) { }

	public void ResetVisibility() { }

	public void SetCorrectRendererState(bool isVisible, bool isVisibleShadow) { }

}

