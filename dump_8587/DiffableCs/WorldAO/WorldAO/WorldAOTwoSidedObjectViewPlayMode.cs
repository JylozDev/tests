namespace WorldAO;

public class WorldAOTwoSidedObjectViewPlayMode : MonoBehaviour
{
	private static readonly List<Material> _reusedSharedMaterialsBuffer; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private WorldAOTwoSidedObjectRuntimeData <RuntimeData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Vector4 <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Vector4 <Normal>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <Intensity>k__BackingField; //Field offset: 0x48

	public float Intensity
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Vector4 Normal
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector4 Position
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public WorldAOTwoSidedObjectRuntimeData RuntimeData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static WorldAOTwoSidedObjectViewPlayMode() { }

	public WorldAOTwoSidedObjectViewPlayMode() { }

	private void Awake() { }

	[CompilerGenerated]
	public float get_Intensity() { }

	[CompilerGenerated]
	public Vector4 get_Normal() { }

	[CompilerGenerated]
	public Vector4 get_Position() { }

	[CompilerGenerated]
	public WorldAOTwoSidedObjectRuntimeData get_RuntimeData() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void set_Intensity(float value) { }

	[CompilerGenerated]
	public void set_Normal(Vector4 value) { }

	[CompilerGenerated]
	public void set_Position(Vector4 value) { }

	[CompilerGenerated]
	public void set_RuntimeData(WorldAOTwoSidedObjectRuntimeData value) { }

	private void SetupMaterialProperties(Renderer renderer) { }

	private void SetupShaderData(Material material) { }

}

