namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public class OccludeeRendererParticleSystems : OccludeeRendererBase
{
	private readonly OccludeesParticleSystems _occludeesParticleSystems; //Field offset: 0x40
	private readonly Bounds[] _occludeeBounds; //Field offset: 0x48

	public OccludeeRendererParticleSystems(SoftwareOcclusionCullingData data) { }

	public virtual void ChangeRenderersVisibility() { }

	public virtual void Dispose(JobHandle jobHandle) { }

	protected virtual NativeArray<Boolean> GetRenderersVisible() { }

	public virtual void RecalculateBoundsAndOBBsIfObjectsMoved() { }

}

