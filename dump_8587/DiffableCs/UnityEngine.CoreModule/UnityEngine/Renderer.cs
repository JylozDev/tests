namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/Renderer.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public class Renderer : Component
{

	internal bool allowGPUDrivenRendering
	{
		internal set { } //Length: 134
	}

	[NativeProperty("IsDynamicOccludee")]
	public bool allowOcclusionWhenDynamic
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Bounds bounds
	{
		[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = True)]
		 get { } //Length: 148
	}

	public bool enabled
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool forceRenderingOff
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public bool isPartOfStaticBatch
	{
		[NativeName("IsPartOfStaticBatch")]
		 get { } //Length: 118
	}

	public bool isVisible
	{
		[NativeName("IsVisibleInScene")]
		 get { } //Length: 118
	}

	public int lightmapIndex
	{
		 set { } //Length: 134
	}

	public Vector4 lightmapScaleOffset
	{
		 set { } //Length: 131
	}

	public LightProbeUsage lightProbeUsage
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Bounds localBounds
	{
		[FreeFunction(Name = "RendererScripting::GetLocalBounds", HasExplicitThis = True)]
		 get { } //Length: 148
		[NativeName("SetLocalAABB")]
		 set { } //Length: 133
	}

	public Material material
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public Material[] materials
	{
		 get { } //Length: 118
		 set { } //Length: 8
	}

	public MotionVectorGenerationMode motionVectorGenerationMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Transform probeAnchor
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public bool receiveShadows
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public ReflectionProbeUsage reflectionProbeUsage
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public uint renderingLayerMask
	{
		 set { } //Length: 131
	}

	public ShadowCastingMode shadowCastingMode
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Material sharedMaterial
	{
		 get { } //Length: 144
		 set { } //Length: 186
	}

	public Material[] sharedMaterials
	{
		 get { } //Length: 118
		 set { } //Length: 8
	}

	internal bool smallMeshCulling
	{
		internal set { } //Length: 134
	}

	internal int sortingGroupID
	{
		internal get { } //Length: 118
	}

	internal int sortingGroupOrder
	{
		internal get { } //Length: 118
	}

	public int sortingLayerID
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public int sortingOrder
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Renderer() { }

	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = True)]
	private void CopyMaterialArray(out Material[] m) { }

	private static void CopyMaterialArray_Injected(IntPtr _unity_self, out Material[] m) { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterialArray", HasExplicitThis = True)]
	private void CopySharedMaterialArray(out Material[] m) { }

	private static void CopySharedMaterialArray_Injected(IntPtr _unity_self, out Material[] m) { }

	public bool get_allowOcclusionWhenDynamic() { }

	private static bool get_allowOcclusionWhenDynamic_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = True)]
	public Bounds get_bounds() { }

	private static void get_bounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	public bool get_enabled() { }

	private static bool get_enabled_Injected(IntPtr _unity_self) { }

	public bool get_forceRenderingOff() { }

	private static bool get_forceRenderingOff_Injected(IntPtr _unity_self) { }

	[NativeName("IsPartOfStaticBatch")]
	public bool get_isPartOfStaticBatch() { }

	private static bool get_isPartOfStaticBatch_Injected(IntPtr _unity_self) { }

	[NativeName("IsVisibleInScene")]
	public bool get_isVisible() { }

	private static bool get_isVisible_Injected(IntPtr _unity_self) { }

	public LightProbeUsage get_lightProbeUsage() { }

	private static LightProbeUsage get_lightProbeUsage_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetLocalBounds", HasExplicitThis = True)]
	public Bounds get_localBounds() { }

	private static void get_localBounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	public Material get_material() { }

	public Material[] get_materials() { }

	public MotionVectorGenerationMode get_motionVectorGenerationMode() { }

	private static MotionVectorGenerationMode get_motionVectorGenerationMode_Injected(IntPtr _unity_self) { }

	public Transform get_probeAnchor() { }

	private static IntPtr get_probeAnchor_Injected(IntPtr _unity_self) { }

	public bool get_receiveShadows() { }

	private static bool get_receiveShadows_Injected(IntPtr _unity_self) { }

	public ReflectionProbeUsage get_reflectionProbeUsage() { }

	private static ReflectionProbeUsage get_reflectionProbeUsage_Injected(IntPtr _unity_self) { }

	public ShadowCastingMode get_shadowCastingMode() { }

	private static ShadowCastingMode get_shadowCastingMode_Injected(IntPtr _unity_self) { }

	public Material get_sharedMaterial() { }

	public Material[] get_sharedMaterials() { }

	internal int get_sortingGroupID() { }

	private static int get_sortingGroupID_Injected(IntPtr _unity_self) { }

	internal int get_sortingGroupOrder() { }

	private static int get_sortingGroupOrder_Injected(IntPtr _unity_self) { }

	public int get_sortingLayerID() { }

	private static int get_sortingLayerID_Injected(IntPtr _unity_self) { }

	public int get_sortingOrder() { }

	private static int get_sortingOrder_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = True)]
	private Material GetMaterial() { }

	private static IntPtr GetMaterial_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = True)]
	private Material[] GetMaterialArray() { }

	private static Material[] GetMaterialArray_Injected(IntPtr _unity_self) { }

	private int GetMaterialCount() { }

	private static int GetMaterialCount_Injected(IntPtr _unity_self) { }

	public void GetMaterials(List<Material> m) { }

	public void GetPropertyBlock(MaterialPropertyBlock properties) { }

	[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = True)]
	private Material GetSharedMaterial() { }

	private static IntPtr GetSharedMaterial_Injected(IntPtr _unity_self) { }

	[NativeName("GetMaterialArray")]
	private Material[] GetSharedMaterialArray() { }

	private static Material[] GetSharedMaterialArray_Injected(IntPtr _unity_self) { }

	public void GetSharedMaterials(List<Material> m) { }

	[FreeFunction(Name = "RendererScripting::GetPropertyBlock", HasExplicitThis = True)]
	internal void Internal_GetPropertyBlock(MaterialPropertyBlock dest) { }

	private static void Internal_GetPropertyBlock_Injected(IntPtr _unity_self, IntPtr dest) { }

	[NativeName("Renderer::GetMaskInteraction")]
	internal SpriteMaskInteraction Internal_GetSpriteMaskInteraction() { }

	private static SpriteMaskInteraction Internal_GetSpriteMaskInteraction_Injected(IntPtr _unity_self) { }

	[FreeFunction(Name = "RendererScripting::SetPropertyBlock", HasExplicitThis = True)]
	internal void Internal_SetPropertyBlock(MaterialPropertyBlock properties) { }

	private static void Internal_SetPropertyBlock_Injected(IntPtr _unity_self, IntPtr properties) { }

	[NativeName("Renderer::SetMaskInteraction")]
	internal void Internal_SetSpriteMaskInteraction(SpriteMaskInteraction maskInteraction) { }

	private static void Internal_SetSpriteMaskInteraction_Injected(IntPtr _unity_self, SpriteMaskInteraction maskInteraction) { }

	internal void set_allowGPUDrivenRendering(bool value) { }

	private static void set_allowGPUDrivenRendering_Injected(IntPtr _unity_self, bool value) { }

	public void set_allowOcclusionWhenDynamic(bool value) { }

	private static void set_allowOcclusionWhenDynamic_Injected(IntPtr _unity_self, bool value) { }

	public void set_enabled(bool value) { }

	private static void set_enabled_Injected(IntPtr _unity_self, bool value) { }

	public void set_forceRenderingOff(bool value) { }

	private static void set_forceRenderingOff_Injected(IntPtr _unity_self, bool value) { }

	public void set_lightmapIndex(int value) { }

	public void set_lightmapScaleOffset(Vector4 value) { }

	public void set_lightProbeUsage(LightProbeUsage value) { }

	private static void set_lightProbeUsage_Injected(IntPtr _unity_self, LightProbeUsage value) { }

	[NativeName("SetLocalAABB")]
	public void set_localBounds(Bounds value) { }

	private static void set_localBounds_Injected(IntPtr _unity_self, in Bounds value) { }

	public void set_material(Material value) { }

	public void set_materials(Material[] value) { }

	public void set_motionVectorGenerationMode(MotionVectorGenerationMode value) { }

	private static void set_motionVectorGenerationMode_Injected(IntPtr _unity_self, MotionVectorGenerationMode value) { }

	public void set_probeAnchor(Transform value) { }

	private static void set_probeAnchor_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_receiveShadows(bool value) { }

	private static void set_receiveShadows_Injected(IntPtr _unity_self, bool value) { }

	public void set_reflectionProbeUsage(ReflectionProbeUsage value) { }

	private static void set_reflectionProbeUsage_Injected(IntPtr _unity_self, ReflectionProbeUsage value) { }

	public void set_renderingLayerMask(uint value) { }

	private static void set_renderingLayerMask_Injected(IntPtr _unity_self, uint value) { }

	public void set_shadowCastingMode(ShadowCastingMode value) { }

	private static void set_shadowCastingMode_Injected(IntPtr _unity_self, ShadowCastingMode value) { }

	public void set_sharedMaterial(Material value) { }

	public void set_sharedMaterials(Material[] value) { }

	internal void set_smallMeshCulling(bool value) { }

	private static void set_smallMeshCulling_Injected(IntPtr _unity_self, bool value) { }

	public void set_sortingLayerID(int value) { }

	private static void set_sortingLayerID_Injected(IntPtr _unity_self, int value) { }

	public void set_sortingOrder(int value) { }

	private static void set_sortingOrder_Injected(IntPtr _unity_self, int value) { }

	[NativeName("SetLightmapIndexInt")]
	private void SetLightmapIndex(int index, LightmapType lt) { }

	private static void SetLightmapIndex_Injected(IntPtr _unity_self, int index, LightmapType lt) { }

	[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = True)]
	private void SetMaterial(Material m) { }

	private static void SetMaterial_Injected(IntPtr _unity_self, IntPtr m) { }

	[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = True)]
	private void SetMaterialArray(Material[] m, int length) { }

	private void SetMaterialArray(Material[] m) { }

	private static void SetMaterialArray_Injected(IntPtr _unity_self, Material[] m, int length) { }

	public void SetMaterials(List<Material> materials) { }

	public void SetPropertyBlock(MaterialPropertyBlock properties) { }

	public void SetSharedMaterials(List<Material> materials) { }

	[FreeFunction(Name = "RendererScripting::SetStaticLightmapST", HasExplicitThis = True)]
	private void SetStaticLightmapST(Vector4 st) { }

	private static void SetStaticLightmapST_Injected(IntPtr _unity_self, in Vector4 st) { }

}

