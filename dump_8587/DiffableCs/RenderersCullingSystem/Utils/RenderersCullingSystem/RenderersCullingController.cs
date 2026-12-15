namespace Utils.RenderersCullingSystem;

[ExecuteInEditMode]
public class RenderersCullingController : MonoBehaviour
{
	private List<Renderer> _renderers; //Field offset: 0x20
	private List<Renderer> _hidingObjectRenderers; //Field offset: 0x28
	private Camera _camera; //Field offset: 0x30
	private RenderersVisibility _visibility; //Field offset: 0x38
	private RenderersCuller[] _renderersCullers; //Field offset: 0x40
	private JobHandle _jobHandle; //Field offset: 0x48
	private bool _cullingJobStarted; //Field offset: 0x58
	[Range(0, 1300)]
	public float Distance; //Field offset: 0x5C

	public List<Renderer> HidingObjectRenderers
	{
		 get { } //Length: 5
	}

	public List<Renderer> Renderers
	{
		 get { } //Length: 5
	}

	public RenderersCullingController() { }

	private void FreeArrayMemory() { }

	public List<Renderer> get_HidingObjectRenderers() { }

	public List<Renderer> get_Renderers() { }

	private void LateUpdate() { }

	public void ManualUpdate(RenderersCullingCommonSettings commonSettings, RenderersCullingPreset renderersCullingPreset, RenderersCullingPreset hidingObjectRenderersCullingPreset) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ReInitialize() { }

	public void SetRenderers(List<Renderer> renderers, List<Renderer> hidingObjectRenderers, RenderersVisibility visibility) { }

}

