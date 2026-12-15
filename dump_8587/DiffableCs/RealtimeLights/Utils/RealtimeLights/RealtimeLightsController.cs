namespace Utils.RealtimeLights;

public class RealtimeLightsController : MonoBehaviour, IRealtimeLightsController
{
	private const int _maxLightsCount = 1024; //Field offset: 0x0
	[SerializeField]
	private RealtimeLightsSettings _settings; //Field offset: 0x20
	private Camera _camera; //Field offset: 0x28
	private JobHandle _jobHandle; //Field offset: 0x30
	private bool _jobsStarted; //Field offset: 0x40
	private bool _additionalLightsEnabled; //Field offset: 0x41
	private Dictionary<RealtimeLight, Int32> _realtimeLightToArrayId; //Field offset: 0x48
	private Dictionary<Int32, RealtimeLight> _arrayIdToRealtimeLight; //Field offset: 0x50
	private HashSet<RealtimeLight> _lightsIgnoringSettings; //Field offset: 0x58
	private NativeList<RealtimeLightData> _realtimeLightDatas; //Field offset: 0x60
	private TransformAccessArray _realtimeLightsTransforms; //Field offset: 0x68
	private NativeList<RealtimeLightChange> _lightChanges; //Field offset: 0x70

	public RealtimeLightsController() { }

	[Conditional("UNITY_EDITOR")]
	private void ActualizeLightsSettings() { }

	private void ApplyLightsSettings(bool additionalLightsEnabled) { }

	private void Awake() { }

	private void LateUpdate() { }

	public void ManualUpdate(bool additionalLightsEnabled) { }

	private void OnDestroy() { }

	public override void Register(RealtimeLight realtimeLight) { }

	private void SynchronizeLights() { }

	public override void UnRegister(RealtimeLight realtimeLight) { }

	public override void UpdateDefaultIntensity(RealtimeLight realtimeLight) { }

}

