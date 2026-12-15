namespace Utils.SoftwareOcclusionCulling.Data;

public class OccludeesStaticGeometry
{
	private readonly List<RendererOccludee> _occludeesRenderers; //Field offset: 0x10
	private readonly List<Int32> _renderersWithChangedState; //Field offset: 0x18
	private readonly Boolean[] _rendererStateChanged; //Field offset: 0x20
	public NativeArray<Boolean> RenderersVisible; //Field offset: 0x28
	public NativeArray<Boolean> RenderersShadowsVisible; //Field offset: 0x38

	public OccludeesStaticGeometry(List<RendererOccludee> occludeesRenderers) { }

	public void ApplyRendererStateChanges() { }

	public void Dispose(JobHandle jobHandle) { }

	public void EnableRenderers(NativeList<Int32> renderersIds, bool enable) { }

	public void EnableShadows(NativeList<Int32> renderersIds, bool enable) { }

	private void MarkRendererStateChanged(int index) { }

}

