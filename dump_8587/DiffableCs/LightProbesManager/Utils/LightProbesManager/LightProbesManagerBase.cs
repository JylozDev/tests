namespace Utils.LightProbesManager;

public abstract class LightProbesManagerBase : MonoBehaviour
{
	private const float _minimalDistanceSqForUpdate = 0,0001; //Field offset: 0x0
	private const int _initialLightProbesReceiversCapacity = 512; //Field offset: 0x0
	private static LightProbesManagerBase _instance; //Field offset: 0x0
	[SerializeField]
	protected OrientedBoundingBoxData[] _roomsOBBsDatas; //Field offset: 0x20
	[SerializeField]
	private bool _debugUsingGizmos; //Field offset: 0x28
	protected LightProbesManagerData _data; //Field offset: 0x30
	protected LightProbesManagerDataCustomLightProbes _dataCustomLightProbes; //Field offset: 0x38
	protected Camera _camera; //Field offset: 0x40
	protected CameraPlanes _cameraPlanes; //Field offset: 0x48
	protected JobHandle _jobHandle; //Field offset: 0x50
	private bool _jobsStarted; //Field offset: 0x60
	private Nullable<LightProbeData> _lightProbesManagerSceneAmbientProbe; //Field offset: 0x64
	private bool _alreadyInitialized; //Field offset: 0xD8

	protected abstract CameraPlanes CameraPlanes
	{
		 get { } //Length: 0
	}

	protected abstract LightProbesManagerData Data
	{
		 get { } //Length: 0
	}

	protected abstract LightProbesManagerDataCustomLightProbes DataCustomLightProbes
	{
		 get { } //Length: 0
	}

	protected LightProbesManagerBase() { }

	private void ActualizeAnchorPositionLocals() { }

	private void ApplyLightProbeChange(LightProbeReceiver lightProbeReceiver, int arrayId, LightProbeChange lightProbeChange) { }

	private void ApplyLightProbeChanges() { }

	protected override void Awake() { }

	protected abstract CameraPlanes get_CameraPlanes() { }

	protected abstract LightProbesManagerData get_Data() { }

	protected abstract LightProbesManagerDataCustomLightProbes get_DataCustomLightProbes() { }

	public static LightProbesManagerBase GetInstance(GameObject go) { }

	public static LightProbesManagerBase GetInstanceWithoutSearch() { }

	protected override void Initialize() { }

	protected override void LateUpdate() { }

	protected abstract bool MaterialSettingsDebugSupport() { }

	private void OnDestroy() { }

	protected override void OnDrawGizmos() { }

	public override void Register(CustomLightProbesGroup lightProbesGroup) { }

	public override void Register(LightProbeReceiver lightProbeReceiver) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetInstance() { }

	private void SynchronizeLightProbeChanges() { }

	private bool TryGetAmbientProbe(out LightProbeData lightProbeData) { }

	public override void Unregister(CustomLightProbesGroup lightProbesGroup) { }

	public override void Unregister(LightProbeReceiver lightProbeReceiver) { }

	protected override void Update() { }

}

