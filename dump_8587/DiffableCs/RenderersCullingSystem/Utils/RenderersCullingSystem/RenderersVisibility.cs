namespace Utils.RenderersCullingSystem;

public class RenderersVisibility
{
	private readonly List<Renderer> _renderers; //Field offset: 0x10
	private readonly List<Int32> _hideMasks; //Field offset: 0x18
	private readonly Dictionary<Renderer, Int32> _indices; //Field offset: 0x20

	public RenderersVisibility() { }

	public void Hide(int index, RenderersHideReason reason) { }

	public int Register(Renderer renderer) { }

	public void Reset(RenderersHideReason reason) { }

	private void SetForceRenderingOff(int index, bool forceRenderingOff) { }

	public void Show(int index, RenderersHideReason reason) { }

}

