namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public abstract class OccludeeRendererBase
{
	protected NativeArray<OcclusionObject> Occludees; //Field offset: 0x10
	protected NativeArray<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode; //Field offset: 0x20
	protected NativeList<Int32> RenderersToEnable; //Field offset: 0x30
	protected NativeList<Int32> RenderersToDisable; //Field offset: 0x38

	protected OccludeeRendererBase() { }

	public abstract void ChangeRenderersVisibility() { }

	public void ClearPerFrameData() { }

	public JobHandle CullOccludees(Camera camera, CameraPlanes cameraPlanes, float4x4 cameraViewProjection, RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, float alwaysShowRenderersInRadius, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<Single> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<Single> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<Single> occlusionBuffer2, JobHandle lastDownsampleJobHandle) { }

	public override void Dispose(JobHandle jobHandle) { }

	protected override NativeArray<OcclusionObject> GetOccludees() { }

	protected override NativeArray<OccludeeScreenSizeCullingMode> GetOccludeesScreenSizeCullingMode() { }

	protected abstract NativeArray<Boolean> GetRenderersVisible() { }

	protected void Initialize() { }

	public abstract void RecalculateBoundsAndOBBsIfObjectsMoved() { }

}

