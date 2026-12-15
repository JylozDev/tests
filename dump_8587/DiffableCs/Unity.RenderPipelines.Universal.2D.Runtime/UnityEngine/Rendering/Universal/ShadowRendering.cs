namespace UnityEngine.Rendering.Universal;

[Extension]
internal static class ShadowRendering
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer2DResources, Shader> <>9__23_0; //Field offset: 0x8
		public static Func<Renderer2DResources, Shader> <>9__24_0; //Field offset: 0x10
		public static Func<Renderer2DResources, Shader> <>9__25_0; //Field offset: 0x18
		public static Func<Renderer2DResources, Shader> <>9__26_0; //Field offset: 0x20
		public static Func<Renderer2DResources, Shader> <>9__27_0; //Field offset: 0x28
		public static Func<Renderer2DResources, Shader> <>9__28_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal Shader <GetGeometryShadowMaterial>b__27_0(Renderer2DResources r) { }

		internal Shader <GetGeometryUnshadowMaterial>b__28_0(Renderer2DResources r) { }

		internal Shader <GetProjectedShadowMaterial>b__23_0(Renderer2DResources r) { }

		internal Shader <GetProjectedUnshadowMaterial>b__24_0(Renderer2DResources r) { }

		internal Shader <GetSpriteShadowMaterial>b__25_0(Renderer2DResources r) { }

		internal Shader <GetSpriteUnshadowMaterial>b__26_0(Renderer2DResources r) { }

	}

	public enum ShadowTestType : int
	{
		Always = 0,
		Unshadow = 1,
	}

	private static readonly int k_LightPosID; //Field offset: 0x0
	private static readonly int k_ShadowRadiusID; //Field offset: 0x4
	private static readonly int k_ShadowColorMaskID; //Field offset: 0x8
	private static readonly int k_ShadowModelMatrixID; //Field offset: 0xC
	private static readonly int k_ShadowModelInvMatrixID; //Field offset: 0x10
	private static readonly int k_ShadowModelScaleID; //Field offset: 0x14
	private static readonly int k_ShadowContractionDistanceID; //Field offset: 0x18
	private static readonly int k_ShadowAlphaCutoffID; //Field offset: 0x1C
	private static readonly int k_SoftShadowAngle; //Field offset: 0x20
	private static readonly int k_ShadowSoftnessFalloffIntensityID; //Field offset: 0x24
	private static readonly int k_ShadowShadowColorID; //Field offset: 0x28
	private static readonly int k_ShadowUnshadowColorID; //Field offset: 0x2C
	private static readonly ProfilingSampler m_ProfilingSamplerShadows; //Field offset: 0x30
	private static readonly ProfilingSampler m_ProfilingSamplerShadowsA; //Field offset: 0x38
	private static readonly ProfilingSampler m_ProfilingSamplerShadowsR; //Field offset: 0x40
	private static readonly ProfilingSampler m_ProfilingSamplerShadowsG; //Field offset: 0x48
	private static readonly ProfilingSampler m_ProfilingSamplerShadowsB; //Field offset: 0x50
	private static readonly float k_MaxShadowSoftnessAngle; //Field offset: 0x58
	private static readonly Color k_ShadowColorLookup; //Field offset: 0x5C
	private static readonly Color k_UnshadowColorLookup; //Field offset: 0x6C

	private static ShadowRendering() { }

	private static void CalculateFrustumCornersOrthographic(Camera camera, float distance, NativeArray<Vector3> corners) { }

	private static void CalculateFrustumCornersPerspective(Camera camera, float distance, NativeArray<Vector3> corners) { }

	private static Bounds CalculateWorldSpaceBounds(Camera camera, ILight2DCullResult cullResult) { }

	internal static void CallOnBeforeRender(Camera camera, ILight2DCullResult cullResult) { }

	private static Material CreateMaterial(Shader shader, int offset, int pass) { }

	[Extension]
	private static Material GetGeometryShadowMaterial(Renderer2DData rendererData) { }

	[Extension]
	private static Material GetGeometryUnshadowMaterial(Renderer2DData rendererData) { }

	[Extension]
	internal static Material GetProjectedShadowMaterial(Renderer2DData rendererData) { }

	private static Material GetProjectedShadowMaterial(Material material, Func<Renderer2DResources, Shader> shaderFunc, int offset, int pass) { }

	[Extension]
	internal static Material GetProjectedUnshadowMaterial(Renderer2DData rendererData) { }

	private static Renderer GetRendererFromCaster(ShadowCaster2D shadowCaster, Light2D light, int layerToRender) { }

	private static int GetRendererSubmeshes(Renderer renderer, ShadowCaster2D shadowCaster2D) { }

	[Extension]
	private static Material GetSpriteShadowMaterial(Renderer2DData rendererData) { }

	[Extension]
	private static Material GetSpriteUnshadowMaterial(Renderer2DData rendererData) { }

	internal static void PrerenderShadows(UnsafeCommandBuffer cmdBuffer, Renderer2DData rendererData, ref LayerBatch layer, Light2D light, int shadowIndex, float shadowIntensity) { }

	private static void RenderProjectedShadows(UnsafeCommandBuffer cmdBuffer, int layerToRender, Light2D light, List<ShadowCaster2D> shadowCasters, Material projectedShadowsMaterial, int pass, ShadowTestType shadowTestType) { }

	private static void RenderShadows(UnsafeCommandBuffer cmdBuffer, Renderer2DData rendererData, ref LayerBatch layer, Light2D light) { }

	private static void RenderSpriteShadow(UnsafeCommandBuffer cmdBuffer, int layerToRender, Light2D light, List<ShadowCaster2D> shadowCasters, Material spriteShadowMaterial, Material spriteUnshadowMaterial, Material geometryShadowMaterial, Material geometryUnshadowMaterial, int pass, ShadowTestType shadowTestType) { }

	internal static void SetGlobalShadowProp(IRasterCommandBuffer cmdBuffer) { }

	private static void SetShadowProjectionGlobals(UnsafeCommandBuffer cmdBuffer, ShadowCaster2D shadowCaster, Light2D light) { }

	private static bool ShadowCasterIsVisible(ShadowCaster2D shadowCaster) { }

	internal static bool ShadowTest(ShadowTestType shadowTestType, ShadowCaster2D shadowCaster) { }

}

