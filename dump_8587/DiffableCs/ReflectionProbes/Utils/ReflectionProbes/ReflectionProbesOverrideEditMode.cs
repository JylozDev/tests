namespace Utils.ReflectionProbes;

[ExecuteInEditMode]
public class ReflectionProbesOverrideEditMode : MonoBehaviour
{
	private static MaterialPropertyBlock _materialPropertyBlock; //Field offset: 0x0
	public ReflectionProbesOverrideMode Mode; //Field offset: 0x20
	public ReflectionProbe ReflectionProbe; //Field offset: 0x28
	public Cubemap Cubemap; //Field offset: 0x30
	[Range(0, 10)]
	public float CubemapIntensity; //Field offset: 0x38
	public bool UseSkyController; //Field offset: 0x3C
	public List<GameObject> TargetGameObjects; //Field offset: 0x40
	public List<MeshRenderer> TargetMeshRenderers; //Field offset: 0x48
	public List<Material> TargetMaterials; //Field offset: 0x50
	public List<MeshRenderer> OutsideGlass; //Field offset: 0x58
	public List<MeshRenderer> InsideGlass; //Field offset: 0x60
	private List<MeshRenderer> _actualTargetMeshRenderers; //Field offset: 0x68
	private SkyController _skyController; //Field offset: 0x70

	public SkyController SkyController
	{
		 get { } //Length: 161
	}

	public ReflectionProbesOverrideEditMode() { }

	public void ActualizeRenderers() { }

	public SkyController get_SkyController() { }

	public List<MeshRenderer> GetActualTargetMeshRenderers() { }

	private static MaterialPropertyBlock GetMaterialPropertyBlock() { }

	private static float GetShaderOverrideMode(ReflectionProbesOverrideMode reflectionProbesOverrideMode) { }

	private bool MeshRendererHasTargetMaterial(MeshRenderer meshRenderer) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static void RemoveMaterialPropertyBlockOnRenderers(List<MeshRenderer> meshRenderers) { }

	private static void SetupDisabled(List<MeshRenderer> meshRenderers) { }

	private void SetupSingleMode(List<MeshRenderer> meshRenderers, ReflectionProbeShaderData reflectionProbeShaderData) { }

	private void SetupSingleMode(List<MeshRenderer> meshRenderers, Cubemap cubemap, float intensity) { }

	public bool TryGetReflectionProbeShaderData(out ReflectionProbeShaderData reflectionProbeShaderData) { }

	private void Update() { }

}

