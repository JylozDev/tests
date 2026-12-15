namespace ShinySSRR;

[ExecuteInEditMode]
public class Reflections : MonoBehaviour
{
	internal class SSR_Renderer
	{
		public Renderer renderer; //Field offset: 0x10
		public Material[] ssrMaterials; //Field offset: 0x18
		public readonly List<Material> originalMaterials; //Field offset: 0x20
		private readonly List<Material> tempMaterials; //Field offset: 0x28
		public bool isInitialized; //Field offset: 0x30
		public bool exclude; //Field offset: 0x31
		public Collider collider; //Field offset: 0x38
		public bool hasStaticBounds; //Field offset: 0x40
		public Bounds staticBounds; //Field offset: 0x44

		public SSR_Renderer() { }

		public void CheckMaterialChanges(Material shinyMat) { }

		public void DestroyMaterials() { }

		public void Init(Material ssrMat) { }

		public void UpdateMaterialProperties() { }

		public void UpdateMaterialProperties(Reflections go, ShinyScreenSpaceRaytracedReflections globalSettings) { }

	}

	public static readonly List<Reflections> instances; //Field offset: 0x0
	public static bool needUpdateMaterials; //Field offset: 0x8
	public static Reflections currentEditingReflections; //Field offset: 0x10
	[Tooltip("Prevent this object from receiving reflections")]
	public bool ignore; //Field offset: 0x20
	[Tooltip("On which objects should reflections apply")]
	public Scope scope; //Field offset: 0x24
	[Tooltip("Include only objects matching this layer mask")]
	public LayerMask layerMask; //Field offset: 0x28
	[Tooltip("Include only objects including this text")]
	public string nameFilter; //Field offset: 0x30
	[Tooltip("Optionally specify which submeshes can receive reflections. Set this to 0 to apply reflections to all submeshes.")]
	public int subMeshMask; //Field offset: 0x38
	[Header("Material Features")]
	[Tooltip("Source for the smoothness map")]
	public SmoothnessSource smoothnessSource; //Field offset: 0x3C
	public Texture customSmoothnessMap; //Field offset: 0x40
	[Tooltip("Custom material property name for the smoothness map")]
	public string materialSmoothnessMapPropertyName; //Field offset: 0x48
	[Tooltip("Custom material property name for the metallic intensity")]
	public string materialReflectivityPropertyName; //Field offset: 0x50
	[Tooltip("Custom material property name for the smoothness intensity")]
	public string materialSmoothnessIntensityPropertyName; //Field offset: 0x58
	[Range(0, 1)]
	[Tooltip("Smoothness value used if material has no smoothness property.")]
	public float smoothness; //Field offset: 0x60
	[Range(0, 1)]
	[Tooltip("Metallic value used if material has no metallic property.")]
	public float metallic; //Field offset: 0x64
	[Tooltip("Apply a different smoothness multiplier per submesh")]
	public bool perSubMeshSmoothness; //Field offset: 0x68
	[Tooltip("Smoothness values per each submesh")]
	public SubMeshSettingsData[] subMeshSettings; //Field offset: 0x70
	public NormalSource normalSource; //Field offset: 0x78
	[Tooltip("The normal/bump map")]
	public Texture normalMap; //Field offset: 0x80
	[Tooltip("The normal map strength")]
	public float normalMapStrength; //Field offset: 0x88
	[Tooltip("Custom material property name for the normal map")]
	public string materialNormalMapPropertyName; //Field offset: 0x90
	[Tooltip("Custom material property name for the normal map strength")]
	public string materialNormalMapScalePropertyName; //Field offset: 0x98
	public OcclusionSource occlusionSource; //Field offset: 0xA0
	[Tooltip("The occlusion map")]
	public Texture occlusionMap; //Field offset: 0xA8
	[Range(0, 1)]
	[Tooltip("The occlusion strength")]
	public float occlusionStrength; //Field offset: 0xB0
	[Tooltip("Custom material property name for the occlusion map")]
	public string materialOcclusionMapPropertyName; //Field offset: 0xB8
	[Tooltip("Custom material property name for the occlusion strength")]
	public string materialOcclusionStrengthPropertyName; //Field offset: 0xC0
	[Header("Raytracing Settings")]
	public bool overrideGlobalSettings; //Field offset: 0xC8
	[Range(4, 128)]
	[Tooltip("Max number of samples used during the raymarch loop")]
	public int sampleCount; //Field offset: 0xCC
	[HideInInspector]
	public float stepSize; //Field offset: 0xD0
	[Tooltip("Maximum reflection distance")]
	public float maxRayLength; //Field offset: 0xD4
	[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
	public float thickness; //Field offset: 0xD8
	[Range(0, 16)]
	[Tooltip("Number of refinements steps when a reflection hit is found")]
	public int binarySearchIterations; //Field offset: 0xDC
	[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
	public bool refineThickness; //Field offset: 0xE0
	[Range(0.005, 1)]
	[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
	public float thicknessFine; //Field offset: 0xE4
	[Tooltip("Reflection decay with distance to reflective point")]
	public float decay; //Field offset: 0xE8
	[Range(0, 1)]
	[Tooltip("Reduces reflection based on view angle")]
	public float fresnel; //Field offset: 0xEC
	[Min(0)]
	[Tooltip("Ray dispersion with distance")]
	public float fuzzyness; //Field offset: 0xF0
	[Tooltip("Makes sharpen reflections near objects")]
	public float contactHardening; //Field offset: 0xF4
	[Range(0, 1)]
	[Tooltip("Jitter helps smoothing edges")]
	public float jitter; //Field offset: 0xF8
	[Header("Special Effects")]
	public Vector2 uvDistortionSpeed; //Field offset: 0xFC
	[Range(0, 1)]
	[Tooltip("Skybox reflection intensity multiplier for this object")]
	public float skyboxMultiplier; //Field offset: 0x104
	public ReflectionsExtension ReflectionsExtension; //Field offset: 0x108
	public readonly List<SSR_Renderer> ssrRenderers; //Field offset: 0x110
	public readonly List<Renderer> renderers; //Field offset: 0x118

	private static Reflections() { }

	public Reflections() { }

	public void ApplyRaytracingPreset(RaytracingPreset preset) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnDrawGizmos() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public void Refresh() { }

	public void UpdateMaterialPropertes() { }

}

