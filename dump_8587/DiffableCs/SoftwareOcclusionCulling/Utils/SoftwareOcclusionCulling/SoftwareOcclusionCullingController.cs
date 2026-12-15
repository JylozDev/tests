namespace Utils.SoftwareOcclusionCulling;

public class SoftwareOcclusionCullingController : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private SoftwareOcclusionCullingData _data; //Field offset: 0x20
	[SerializeField]
	private SoftwareOcclusionCullingDebugger _debugger; //Field offset: 0x28
	[SerializeField]
	private RealtimeLightsSettings _realtimeLightsSettings; //Field offset: 0x30
	private SoftwareOcclusionCullingRenderer _softwareOcclusionCullingRenderer; //Field offset: 0x38
	private int _previousScreenWidth; //Field offset: 0x40
	private int _previousScreenHeight; //Field offset: 0x44
	private readonly SoftwareOcclusionCullingControllerProfiler _profiler; //Field offset: 0x48

	public SoftwareOcclusionCullingController() { }

	private void Awake() { }

	private bool IsDataValid() { }

	public void ManualUpdate(RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, bool isShadowsEnabled, bool additionalLightsEnabled, SoftwareOcclusionCullingSettings settings) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RenderPipelineManagerOnBeginCameraRendering(ScriptableRenderContext context, Camera cam) { }

	public void SetData(SoftwareOcclusionCullingData data) { }

}

