namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/index.html?subfolder=/manual/2DRendererData-overview.html")]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.Universal", "Unity.RenderPipelines.Universal.Runtime", null)]
[ReloadGroup]
public class Renderer2DData : ScriptableRendererData
{
	public enum Renderer2DDefaultMaterialType : int
	{
		Lit = 0,
		Unlit = 1,
		Custom = 2,
	}

	[SerializeField]
	private LayerMask m_LayerMask; //Field offset: 0x48
	[SerializeField]
	private TransparencySortMode m_TransparencySortMode; //Field offset: 0x4C
	[SerializeField]
	private Vector3 m_TransparencySortAxis; //Field offset: 0x50
	[SerializeField]
	private float m_HDREmulationScale; //Field offset: 0x5C
	[Range(0.01, 1)]
	[SerializeField]
	private float m_LightRenderTextureScale; //Field offset: 0x60
	[FormerlySerializedAs("m_LightOperations")]
	[SerializeField]
	private Light2DBlendStyle[] m_LightBlendStyles; //Field offset: 0x68
	[SerializeField]
	private bool m_UseDepthStencilBuffer; //Field offset: 0x70
	[SerializeField]
	private bool m_UseCameraSortingLayersTexture; //Field offset: 0x71
	[SerializeField]
	private int m_CameraSortingLayersTextureBound; //Field offset: 0x74
	[SerializeField]
	private Downsampling m_CameraSortingLayerDownsamplingMethod; //Field offset: 0x78
	[SerializeField]
	private uint m_MaxLightRenderTextureCount; //Field offset: 0x7C
	[SerializeField]
	private uint m_MaxShadowRenderTextureCount; //Field offset: 0x80
	[SerializeField]
	private PostProcessData m_PostProcessData; //Field offset: 0x88
	[CompilerGenerated]
	private readonly Dictionary<UInt32, Material> <lightMaterials>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Material <spriteSelfShadowMaterial>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Material <spriteUnshadowMaterial>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Material <geometrySelfShadowMaterial>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Material <geometryUnshadowMaterial>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Material <projectedShadowMaterial>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Material <projectedUnshadowMaterial>k__BackingField; //Field offset: 0xC0
	internal RTHandle normalsRenderTarget; //Field offset: 0xC8
	internal RTHandle cameraSortingLayerRenderTarget; //Field offset: 0xD0
	[CompilerGenerated]
	private ILight2DCullResult <lightCullResult>k__BackingField; //Field offset: 0xD8

	internal Downsampling cameraSortingLayerDownsamplingMethod
	{
		internal get { } //Length: 4
	}

	internal int cameraSortingLayerTextureBound
	{
		internal get { } //Length: 4
	}

	internal Material geometrySelfShadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Material geometryUnshadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public float hdrEmulationScale
	{
		 get { } //Length: 6
	}

	internal LayerMask layerMask
	{
		internal get { } //Length: 4
	}

	public Light2DBlendStyle[] lightBlendStyles
	{
		 get { } //Length: 5
	}

	internal ILight2DCullResult lightCullResult
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Dictionary<UInt32, Material> lightMaterials
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal uint lightRenderTextureMemoryBudget
	{
		internal get { } //Length: 4
	}

	internal float lightRenderTextureScale
	{
		internal get { } //Length: 6
	}

	internal PostProcessData postProcessData
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal Material projectedShadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Material projectedUnshadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal uint shadowRenderTextureMemoryBudget
	{
		internal get { } //Length: 7
	}

	internal Material spriteSelfShadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Material spriteUnshadowMaterial
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal Vector3 transparencySortAxis
	{
		internal get { } //Length: 19
	}

	internal TransparencySortMode transparencySortMode
	{
		internal get { } //Length: 4
	}

	internal bool useCameraSortingLayerTexture
	{
		internal get { } //Length: 5
	}

	internal bool useDepthStencilBuffer
	{
		internal get { } //Length: 5
	}

	public Renderer2DData() { }

	protected virtual ScriptableRenderer Create() { }

	internal void Dispose() { }

	internal Downsampling get_cameraSortingLayerDownsamplingMethod() { }

	internal int get_cameraSortingLayerTextureBound() { }

	[CompilerGenerated]
	internal Material get_geometrySelfShadowMaterial() { }

	[CompilerGenerated]
	internal Material get_geometryUnshadowMaterial() { }

	public float get_hdrEmulationScale() { }

	internal LayerMask get_layerMask() { }

	public Light2DBlendStyle[] get_lightBlendStyles() { }

	[CompilerGenerated]
	internal ILight2DCullResult get_lightCullResult() { }

	[CompilerGenerated]
	internal Dictionary<UInt32, Material> get_lightMaterials() { }

	internal uint get_lightRenderTextureMemoryBudget() { }

	internal float get_lightRenderTextureScale() { }

	internal PostProcessData get_postProcessData() { }

	[CompilerGenerated]
	internal Material get_projectedShadowMaterial() { }

	[CompilerGenerated]
	internal Material get_projectedUnshadowMaterial() { }

	internal uint get_shadowRenderTextureMemoryBudget() { }

	[CompilerGenerated]
	internal Material get_spriteSelfShadowMaterial() { }

	[CompilerGenerated]
	internal Material get_spriteUnshadowMaterial() { }

	internal Vector3 get_transparencySortAxis() { }

	internal TransparencySortMode get_transparencySortMode() { }

	internal bool get_useCameraSortingLayerTexture() { }

	internal bool get_useDepthStencilBuffer() { }

	protected virtual void OnEnable() { }

	[CompilerGenerated]
	internal void set_geometrySelfShadowMaterial(Material value) { }

	[CompilerGenerated]
	internal void set_geometryUnshadowMaterial(Material value) { }

	[CompilerGenerated]
	internal void set_lightCullResult(ILight2DCullResult value) { }

	internal void set_postProcessData(PostProcessData value) { }

	[CompilerGenerated]
	internal void set_projectedShadowMaterial(Material value) { }

	[CompilerGenerated]
	internal void set_projectedUnshadowMaterial(Material value) { }

	[CompilerGenerated]
	internal void set_spriteSelfShadowMaterial(Material value) { }

	[CompilerGenerated]
	internal void set_spriteUnshadowMaterial(Material value) { }

}

