namespace Utils.LensFlareCullingSystem;

public class LensFlareController : MonoBehaviour
{
	private const int _maxCount = 1024; //Field offset: 0x0
	private static LensFlareController _instance; //Field offset: 0x0
	[SerializeField]
	private LensFlareCullingSettings _defaultCullingSettings; //Field offset: 0x20
	private Camera _camera; //Field offset: 0x28
	private JobHandle _jobHandle; //Field offset: 0x30
	private bool _jobsStarted; //Field offset: 0x40
	private bool _alreadyInitialized; //Field offset: 0x41
	private Dictionary<LensFlareCullingView, Int32> _lensFlareToArrayId; //Field offset: 0x48
	private Dictionary<Int32, LensFlareCullingView> _arrayIdToLensFlare; //Field offset: 0x50
	private NativeList<LensFlareData> _lensFlareDatas; //Field offset: 0x58
	private TransformAccessArray _lensFlareTransforms; //Field offset: 0x60
	private NativeList<LensFlareChange> _lensFlareChanges; //Field offset: 0x68

	public static LensFlareController Instance
	{
		 get { } //Length: 682
	}

	public LensFlareController() { }

	private void ActualizeLensFlareDistances() { }

	private void ApplyLensFlareChanges() { }

	private void Awake() { }

	public static LensFlareController get_Instance() { }

	private void LateUpdate() { }

	public void ManualUpdate() { }

	private void OnDestroy() { }

	public void Register(LensFlareCullingView lensFlareCullingView) { }

	public void UnRegister(LensFlareCullingView lensFlareCullingView) { }

	public void UpdateDefaultIntensity(LensFlareCullingView lensFlareCullingView) { }

}

