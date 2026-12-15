namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public class OccludeeShadowRenderer : IDisposable
{
	private readonly OccludeesStaticGeometry _occludeesStaticGeometry; //Field offset: 0x10
	private readonly OccludeeRendererDynamicObjects _occludeeRendererDynamicObjects; //Field offset: 0x18
	private readonly Transform _directionalLightTransform; //Field offset: 0x20
	private readonly Camera _shadowsCamera; //Field offset: 0x28
	private readonly Transform _shadowsCameraTransform; //Field offset: 0x30
	private readonly CameraPlanes _shadowCameraPlanes; //Field offset: 0x38
	private readonly UniversalRenderPipelineAsset _universalRenderPipelineAsset; //Field offset: 0x40
	private NativeArray<OcclusionObject> _occludees; //Field offset: 0x48
	private NativeArray<Bounds> _occludeesBounds; //Field offset: 0x58
	private NativeList<Int32> _renderersToEnableShadows; //Field offset: 0x68
	private NativeList<Int32> _renderersToDisableShadows; //Field offset: 0x70
	private NativeList<Int32> _dynamicRenderersToEnableShadows; //Field offset: 0x78
	private NativeList<Int32> _dynamicRenderersToDisableShadows; //Field offset: 0x80
	private JobHandle _jobHandle; //Field offset: 0x88

	public OccludeeShadowRenderer(Transform rootTransform, SoftwareOcclusionCullingData data, OccludeesStaticGeometry occludeesStaticGeometry, OccludeeRendererDynamicObjects occludeeRendererDynamicObjects) { }

	public override void Dispose() { }

	private void EnsureDynamicListsCapacity(int capacity) { }

	public void LateUpdate() { }

	private JobHandle ScheduleShadowCulling(NativeArray<OcclusionObject> occludees, NativeArray<Bounds> occludeesBounds, NativeArray<Boolean> renderersShadowVisible, NativeList<Int32> renderersToEnableShadows, NativeList<Int32> renderersToDisableShadows, Camera camera, NativeArray<Plane> cameraPlanes, float4x4 cameraViewProjection, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<Single> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<Single> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<Single> occlusionBuffer2, JobHandle cameraOcclusionBufferGeneration) { }

	public void Update(Camera camera, NativeArray<Plane> cameraPlanes, float4x4 cameraViewProjection, int2 occlusionBuffer0Size, float2 occlusionViewport0Size, NativeArray<Single> occlusionBuffer0, int2 occlusionBuffer1Size, float2 occlusionViewport1Size, NativeArray<Single> occlusionBuffer1, int2 occlusionBuffer2Size, float2 occlusionViewport2Size, NativeArray<Single> occlusionBuffer2, JobHandle cameraOcclusionBufferGeneration) { }

}

