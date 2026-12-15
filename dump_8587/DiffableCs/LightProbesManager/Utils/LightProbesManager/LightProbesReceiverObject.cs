namespace Utils.LightProbesManager;

[ExecuteAlways]
[RequireComponent(typeof(LightProbeReceiver))]
public class LightProbesReceiverObject : MonoBehaviour, ISharedMaterialsProvider, ISharedRendererProvider
{
	[SerializeField]
	private OrientedBoundingBoxData _boundingBoxData; //Field offset: 0x20
	[SerializeField]
	private LightProbeReceiver _lightProbeReceiver; //Field offset: 0x48
	[SerializeField]
	private List<MeshRenderer> _meshRenderers; //Field offset: 0x50
	[SerializeField]
	private bool _twoSidedMode; //Field offset: 0x58
	[SerializeField]
	private Vector3 _planePosition; //Field offset: 0x5C
	[SerializeField]
	private Vector3 _planeNormal; //Field offset: 0x68
	[Range(-1, 1)]
	[SerializeField]
	private float _blendStart; //Field offset: 0x74
	[Range(-1, 1)]
	[SerializeField]
	private float _blendEnd; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceProvider <MaterialInstanceProvider>k__BackingField; //Field offset: 0x80
	private List<MeshRenderer> _previousMeshRenderers; //Field offset: 0x88
	[CompilerGenerated]
	private Action MaterialsUpdated; //Field offset: 0x90

	public override event Action MaterialsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public private MaterialInstanceProvider MaterialInstanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public LightProbesReceiverObject() { }

	[CompilerGenerated]
	public override void add_MaterialsUpdated(Action value) { }

	private void Awake() { }

	[CompilerGenerated]
	public MaterialInstanceProvider get_MaterialInstanceProvider() { }

	public override List<Material> GetMaterials() { }

	public override List<Renderer> GetRenderers() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnMaterialsUpdated() { }

	public void Register() { }

	[CompilerGenerated]
	public override void remove_MaterialsUpdated(Action value) { }

	[CompilerGenerated]
	private void set_MaterialInstanceProvider(MaterialInstanceProvider value) { }

	private static Bounds TransformBounds(Bounds bounds, Matrix4x4 matrix) { }

	private void Unregister() { }

}

