namespace Utils.RenderersCullingSystem;

public class RenderersCuller
{
	private readonly List<Renderer> _renderers; //Field offset: 0x10
	private readonly RenderersVisibility _visibility; //Field offset: 0x18
	private readonly Int32[] _visibilityIndices; //Field offset: 0x20
	private NativeArray<Single> _renderersSize; //Field offset: 0x28
	private NativeArray<float2> _renderersPositionXZ; //Field offset: 0x38
	private NativeArray<Boolean> _renderersCulled; //Field offset: 0x48
	private NativeList<Int32> _renderersToCull; //Field offset: 0x58
	private NativeList<Int32> _renderersToEnable; //Field offset: 0x60
	private NativeList<Int32> _renderersToDisable; //Field offset: 0x68
	private RenderersCullingPreset _previousCullingPreset; //Field offset: 0x70

	public RenderersCuller(List<Renderer> renderers, RenderersVisibility visibility) { }

	public void Dispose(JobHandle jobHandle) { }

	public void LateUpdate() { }

	public JobHandle Update(float2 cameraPositionXZ, float cameraFieldOfView, RenderersCullingPreset cullingPreset, float distance) { }

}

