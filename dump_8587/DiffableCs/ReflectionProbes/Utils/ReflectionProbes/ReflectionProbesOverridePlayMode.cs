namespace Utils.ReflectionProbes;

public class ReflectionProbesOverridePlayMode : MonoBehaviour
{
	private static readonly List<Material> _reusedSharedMaterialsBuffer; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private ReflectionProbeShaderData <OverrideReflectionProbeShaderData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<ReflectionProbesRendererRuntimeData> <ReflectionProbesRendererRuntimeDatas>k__BackingField; //Field offset: 0x68
	private readonly Dictionary<Renderer, List`1<Int32>> _materialIndices; //Field offset: 0x70

	public ReflectionProbeShaderData OverrideReflectionProbeShaderData
	{
		[CompilerGenerated]
		 get { } //Length: 45
		[CompilerGenerated]
		 set { } //Length: 52
	}

	public List<ReflectionProbesRendererRuntimeData> ReflectionProbesRendererRuntimeDatas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static ReflectionProbesOverridePlayMode() { }

	public ReflectionProbesOverridePlayMode() { }

	private void Awake() { }

	[CompilerGenerated]
	public ReflectionProbeShaderData get_OverrideReflectionProbeShaderData() { }

	[CompilerGenerated]
	public List<ReflectionProbesRendererRuntimeData> get_ReflectionProbesRendererRuntimeDatas() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void set_OverrideReflectionProbeShaderData(ReflectionProbeShaderData value) { }

	[CompilerGenerated]
	public void set_ReflectionProbesRendererRuntimeDatas(List<ReflectionProbesRendererRuntimeData> value) { }

	private void SetShaderData(Material material) { }

	private void SetupMaterials(Renderer renderer) { }

}

