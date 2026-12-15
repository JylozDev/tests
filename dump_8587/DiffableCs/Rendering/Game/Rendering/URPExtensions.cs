namespace Game.Rendering;

[Extension]
public static class URPExtensions
{
	private const string _renderDataListFieldName = "m_RendererDataList"; //Field offset: 0x0
	private static readonly Dictionary<String, FieldInfo> _cachedFieldInfo; //Field offset: 0x0
	private static readonly Dictionary<ValueTuple`3<UniversalRenderPipelineAsset, String, Type>, Object> _cachedFeatures; //Field offset: 0x8

	private static UniversalRenderPipelineAsset UrpAsset
	{
		private get { } //Length: 147
	}

	private static URPExtensions() { }

	[Extension]
	public static void ApplyShadowsQualityPreset(UniversalRenderPipelineAsset asset, ShadowsQualityPreset preset) { }

	[Extension]
	public static void Enable(List<ScriptableRendererFeature> features, bool value) { }

	[Extension]
	public static void ForceReleaseRenderTargets(ScriptableRenderer renderer) { }

	private static UniversalRenderPipelineAsset get_UrpAsset() { }

	[Extension]
	public static LightRenderingMode GetAdditionalLightsRenderingMode(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static bool GetAdditionalLightsShadows(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static float GetCascadeSplit2(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static Vector2 GetCascadeSplit3(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static Vector3 GetCascadeSplit4(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static bool GetMainLightShadows(UniversalRenderPipelineAsset asset) { }

	private static T GetPrivateField(UniversalRenderPipelineAsset asset, string fieldName) { }

	[Extension]
	public static List<ScriptableRendererFeature> GetRendererFeature(UniversalRenderPipelineAsset asset, string name) { }

	public static List<ScriptableRendererFeature> GetRendererFeature(string name) { }

	[Extension]
	public static List<T> GetRendererFeature(UniversalRenderPipelineAsset asset, string name) { }

	[Extension]
	public static Material GetRendererMaterial(ScriptableRenderer renderer, string name) { }

	[Extension]
	public static RTHandle GetRendererTexture(ScriptableRenderer renderer, string name) { }

	[Extension]
	public static RenderingMode GetRenderingMode(ScriptableRenderer renderer) { }

	[Extension]
	public static ShadowsQualityPreset GetShadowsQualityPreset(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static int GetShadowsResolution(UniversalRenderPipelineAsset asset) { }

	[Extension]
	public static void InstantiateAllRenderers(RenderPipelineAsset asset) { }

	[Extension]
	public static bool IsActive(List<ScriptableRendererFeature> features) { }

	[Extension]
	public static bool IsExcludedCameraType(ScriptableRendererFeature scriptableRendererFeature, CameraType cameraType, CameraType excludedCameraTypes = 20) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetCachedFieldInfos() { }

	[Extension]
	public static void SetActive(List<ScriptableRendererFeature> features, bool value) { }

	[Extension]
	public static void SetAdditionalLightsRenderingMode(UniversalRenderPipelineAsset asset, LightRenderingMode mode) { }

	[Extension]
	public static void SetAdditionalLightsShadows(UniversalRenderPipelineAsset asset, bool enable) { }

	[Extension]
	public static void SetCascadeSplit2(UniversalRenderPipelineAsset asset, float cascadeSplit) { }

	[Extension]
	public static void SetCascadeSplit3(UniversalRenderPipelineAsset asset, Vector2 cascadeSplit) { }

	[Extension]
	public static void SetCascadeSplit4(UniversalRenderPipelineAsset asset, Vector3 cascadeSplit) { }

	[Extension]
	public static void SetMainLightShadows(UniversalRenderPipelineAsset asset, bool enable) { }

	private static void SetPrivateField(UniversalRenderPipelineAsset asset, string fieldName, T value) { }

	private static void SetScriptableRendererDataFeatures(ScriptableRendererData scriptableRendererData, List<ScriptableRendererFeature> features) { }

	[Extension]
	public static void SetShadowsResolution(UniversalRenderPipelineAsset asset, int resolution) { }

}

