namespace Utils.SoftwareOcclusionCulling.Data;

public class OccludeesParticleSystems
{
	public readonly List<Renderer> OccludeesRenderers; //Field offset: 0x10
	public NativeArray<Boolean> RenderersVisible; //Field offset: 0x18

	public OccludeesParticleSystems(List<Renderer> occludeesRenderers) { }

	public void Disable(NativeList<Int32> renderersIds) { }

	public void Dispose(JobHandle jobHandle) { }

	public void Enable(NativeList<Int32> renderersIds) { }

}

