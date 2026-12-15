namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public class OccludeeRendererStaticGeometry : OccludeeRendererBase
{
	private OccludeesStaticGeometry _occludeesStaticGeometry; //Field offset: 0x40

	public OccludeeRendererStaticGeometry(SoftwareOcclusionCullingData data, OccludeesStaticGeometry occludeesStaticGeometry) { }

	public virtual void ChangeRenderersVisibility() { }

	protected virtual NativeArray<Boolean> GetRenderersVisible() { }

	public virtual void RecalculateBoundsAndOBBsIfObjectsMoved() { }

}

