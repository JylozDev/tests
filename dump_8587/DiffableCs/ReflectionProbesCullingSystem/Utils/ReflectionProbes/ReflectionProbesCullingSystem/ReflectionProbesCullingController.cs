namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem;

public class ReflectionProbesCullingController : MonoBehaviour
{
	private const int _maxCount = 64; //Field offset: 0x0
	private static ReflectionProbesCullingController _instance; //Field offset: 0x0
	[SerializeField]
	private ReflectionProbesCullingSettings _defaultCullingSettings; //Field offset: 0x20
	private Camera _camera; //Field offset: 0x28
	private JobHandle _jobHandle; //Field offset: 0x30
	private bool _jobsStarted; //Field offset: 0x40
	private bool _alreadyInitialized; //Field offset: 0x41
	private Dictionary<ReflectionProbeCullingView, Int32> _reflectionProbeToArrayId; //Field offset: 0x48
	private Dictionary<Int32, ReflectionProbeCullingView> _arrayIdToReflectionProbe; //Field offset: 0x50
	private NativeList<ReflectionProbesData> _reflectionProbesDatas; //Field offset: 0x58
	private TransformAccessArray _reflectionProbesTransforms; //Field offset: 0x60
	private NativeList<ReflectionProbeChange> _reflectionProbesChanges; //Field offset: 0x68

	public static ReflectionProbesCullingController Instance
	{
		 get { } //Length: 682
	}

	public ReflectionProbesCullingController() { }

	private void ActualizeReflectionProbeDistances() { }

	private void ApplyReflectionProbesChanges() { }

	private void Awake() { }

	public static ReflectionProbesCullingController get_Instance() { }

	private void LateUpdate() { }

	public void ManualUpdate() { }

	private void OnDestroy() { }

	public void Register(ReflectionProbeCullingView reflectionProbeCullingView) { }

	public void UnRegister(ReflectionProbeCullingView reflectionProbeCullingView) { }

}

