namespace UnityEngine.Rendering.Universal;

public static class MainLightShadowCasterPassExtension
{
	private static readonly int _cascadeShadowBlend0Id; //Field offset: 0x0
	private static readonly int _cascadeShadowBlend1Id; //Field offset: 0x4

	private static MainLightShadowCasterPassExtension() { }

	public static void SetCascadeBlendShaderConstants(RasterCommandBuffer cmd, Vector4[] cascadeSplitSpheres, int cascadeCount) { }

}

