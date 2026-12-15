namespace Utils.SoftwareOcclusionCulling;

public class SoftwareOcclusionCullingRenderer : IDisposable
{
	private readonly Transform _rootTransform; //Field offset: 0x10
	private readonly SoftwareOcclusionCullingDebugger _softwareOcclusionCullingDebugger; //Field offset: 0x18
	private readonly CameraPlanes _cameraPlanes; //Field offset: 0x20
	private readonly SoftwareOcclusionCullingData _data; //Field offset: 0x28
	private readonly SoftwareOcclusionCullingSettings _settings; //Field offset: 0x30
	private readonly int _occlusionDepthWidth; //Field offset: 0x38
	private readonly int _occlusionDepthHeight; //Field offset: 0x3C
	private readonly SoftwareOcclusionCullingControllerProfiler _jobWaitProfiler; //Field offset: 0x40
	private readonly int2[] _occlusionBuffersSizes; //Field offset: 0x48
	private readonly float2[] _occlusionViewportSizes; //Field offset: 0x50
	private readonly NativeArray<Single>[] _occlusionBuffers; //Field offset: 0x58
	private NativeArray<float4> _frustumPlanes; //Field offset: 0x60
	private readonly OccludeesStaticGeometry _occludeesStaticGeometry; //Field offset: 0x70
	private readonly List<OccludeeRendererBase> _occludeeRenderers; //Field offset: 0x78
	private readonly OccludeeRendererDynamicObjects _occludeeRendererDynamicObjects; //Field offset: 0x80
	private readonly OccludeeRendererLights _occludeeRendererLights; //Field offset: 0x88
	private NativeArray<JobHandle> _occludeeRenderersJobsHandles; //Field offset: 0x90
	private readonly OccluderRenderer _occluderRenderer; //Field offset: 0xA0
	private readonly int _bucketWidth; //Field offset: 0xA8
	private readonly int _bucketHeight; //Field offset: 0xAC
	private NativeArray<int2> _bucketsXStartEnd; //Field offset: 0xB0
	private readonly NativeArray<Single>[] _occlusionBufferBuckets; //Field offset: 0xC0
	private readonly NativeArray<Int32>[] _occlusionBufferMaskBuckets; //Field offset: 0xC8
	private NativeArray<JobHandle> _bucketJobsHandles; //Field offset: 0xD0
	private JobHandle _jobHandle; //Field offset: 0xE0
	private Camera _camera; //Field offset: 0xF0
	private bool _jobsScheduled; //Field offset: 0xF8
	private int _jobsScheduledFrame; //Field offset: 0xFC
	private float _scheduledNearClipPlane; //Field offset: 0x100
	private float _scheduledFarClipPlane; //Field offset: 0x104
	private OccludeeShadowRenderer _shadowRenderer; //Field offset: 0x108
	private bool _previousIsShadowsEnabled; //Field offset: 0x110

	public SoftwareOcclusionCullingRenderer(Transform rootTransform, SoftwareOcclusionCullingSettings settings, SoftwareOcclusionCullingData data, SoftwareOcclusionCullingDebugger softwareOcclusionCullingDebugger, RealtimeLightsSettings realtimeLightsSettings, int screenWidth, int screenHeight) { }

	public override void Dispose() { }

	public void LateUpdate() { }

	public void Update(RenderersCullingPreset ordinaryObjectsCullingPreset, RenderersCullingPreset hidingObjectsCullingPreset, bool isShadowsEnabled, bool additionalLightsEnabled) { }

}

