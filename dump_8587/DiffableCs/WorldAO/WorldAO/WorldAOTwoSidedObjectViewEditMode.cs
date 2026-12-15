namespace WorldAO;

[ExecuteInEditMode]
[RequireComponent(typeof(MaterialInstanceProvider))]
public class WorldAOTwoSidedObjectViewEditMode : MonoBehaviour
{
	private static MaterialPropertyBlock _mpb; //Field offset: 0x0
	[SerializeField]
	private List<MeshRenderer> _meshRenderers; //Field offset: 0x20
	[SerializeField]
	private Vector3 _planePosition; //Field offset: 0x28
	[SerializeField]
	private Vector3 _planeNormal; //Field offset: 0x34
	[Range(-1, 1)]
	[SerializeField]
	private float _blendStart; //Field offset: 0x40
	[Range(-1, 1)]
	[SerializeField]
	private float _blendEnd; //Field offset: 0x44
	[Range(0, 1)]
	[SerializeField]
	private float _intensity; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceProvider <MaterialInstanceProvider>k__BackingField; //Field offset: 0x50

	public float Intensity
	{
		 get { } //Length: 6
	}

	public private MaterialInstanceProvider MaterialInstanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<MeshRenderer> MeshRenderers
	{
		 get { } //Length: 5
	}

	public WorldAOTwoSidedObjectViewEditMode() { }

	public float get_Intensity() { }

	[CompilerGenerated]
	public MaterialInstanceProvider get_MaterialInstanceProvider() { }

	public List<MeshRenderer> get_MeshRenderers() { }

	public ValueTuple<Vector4, Vector4> GetShaderData() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_MaterialInstanceProvider(MaterialInstanceProvider value) { }

	private void SetupDataUsingMPB() { }

	private void Update() { }

}

