namespace Game.Battle;

public class BlobShadowsController : MonoBehaviour
{
	[SerializeField]
	private Transform _transform; //Field offset: 0x20
	[SerializeField]
	private Renderer _renderer; //Field offset: 0x28
	[Range(0, 1)]
	[SerializeField]
	private float _startAngle; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _endAngle; //Field offset: 0x34
	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider; //Field offset: 0x38
	private readonly int _intensityId; //Field offset: 0x40
	private Material _currentMaterial; //Field offset: 0x48
	private bool _useMaterialInstanceProvider; //Field offset: 0x50

	public BlobShadowsController() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void TakeMaterialInstance(Renderer renderer) { }

	private void Update() { }

}

