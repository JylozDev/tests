namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public class OccludeeRendererLights : OccludeeRendererBase, IRealtimeLightsController
{
	[IsReadOnly]
	private struct LightOcclusionShape
	{
		public readonly float3 LocalCenter; //Field offset: 0x0
		public readonly float3 Scale; //Field offset: 0xC

		public LightOcclusionShape(float3 localCenter, float3 scale) { }

	}

	private const float _minimumBoundsSize = 0,01; //Field offset: 0x0
	private readonly RealtimeLightsSettings _defaultSettings; //Field offset: 0x40
	private readonly HashSet<RealtimeLight> _registeredLights; //Field offset: 0x48
	private readonly Dictionary<RealtimeLight, Boolean> _pendingRegistrationStates; //Field offset: 0x50
	private readonly List<RealtimeLight> _activeLights; //Field offset: 0x58
	private readonly Dictionary<RealtimeLight, Int32> _activeLightIds; //Field offset: 0x60
	private readonly HashSet<RealtimeLight> _lightsWithChangedIntensity; //Field offset: 0x68
	private readonly List<Transform> _activeLightTransforms; //Field offset: 0x70
	private readonly List<LightOcclusionShape> _lightShapes; //Field offset: 0x78
	private readonly List<Vector3> _lightPositions; //Field offset: 0x80
	private readonly List<Quaternion> _lightRotations; //Field offset: 0x88
	private NativeList<OcclusionObject> _lightOccludees; //Field offset: 0x90
	private NativeList<OccludeeScreenSizeCullingMode> _lightOccludeesScreenSizeCullingMode; //Field offset: 0x98
	private NativeList<Boolean> _lightsVisible; //Field offset: 0xA0
	private NativeList<RealtimeLightData> _lightDatas; //Field offset: 0xA8
	private NativeList<RealtimeLightChange> _lightChanges; //Field offset: 0xB0
	private TransformAccessArray _lightTransforms; //Field offset: 0xB8
	private bool _additionalLightsEnabled; //Field offset: 0xC0

	public OccludeeRendererLights(RealtimeLightsSettings defaultSettings) { }

	[Conditional("UNITY_EDITOR")]
	private void ActualizeLightsSettings() { }

	private void AddActiveLight(RealtimeLight realtimeLight) { }

	private void ApplyChangedDefaultIntensities() { }

	private void ApplyLightVisibility(int id) { }

	private void ApplyPendingRegistrationChanges() { }

	private void ChangeLightsVisibility(NativeList<Int32> lightIds, bool isVisible) { }

	public virtual void ChangeRenderersVisibility() { }

	private static LightOcclusionShape CreateLightShape(Light light) { }

	private static OcclusionObject CreateOcclusionObject(Vector3 position, Quaternion rotation, LightOcclusionShape shape) { }

	public virtual void Dispose(JobHandle jobHandle) { }

	private void EnsureCapacity(int requiredCapacity) { }

	protected virtual NativeArray<OcclusionObject> GetOccludees() { }

	protected virtual NativeArray<OccludeeScreenSizeCullingMode> GetOccludeesScreenSizeCullingMode() { }

	protected virtual NativeArray<Boolean> GetRenderersVisible() { }

	private static bool IsActive(RealtimeLight realtimeLight) { }

	public virtual void RecalculateBoundsAndOBBsIfObjectsMoved() { }

	private void Register(RealtimeLight realtimeLight) { }

	private void RemoveActiveLight(RealtimeLight realtimeLight) { }

	private void RestoreLights() { }

	public JobHandle ScheduleLightsUpdate(float3 cameraPosition, JobHandle occlusionJobHandle) { }

	public void SetAdditionalLightsEnabled(bool additionalLightsEnabled) { }

	private void Unregister(RealtimeLight realtimeLight) { }

	private void UpdateDefaultIntensity(RealtimeLight realtimeLight) { }

	private override void Utils.RealtimeLights.IRealtimeLightsController.Register(RealtimeLight realtimeLight) { }

	private override void Utils.RealtimeLights.IRealtimeLightsController.UnRegister(RealtimeLight realtimeLight) { }

	private override void Utils.RealtimeLights.IRealtimeLightsController.UpdateDefaultIntensity(RealtimeLight realtimeLight) { }

}

