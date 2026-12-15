namespace UnityEngine.Rendering;

internal static class VrsShaders
{
	internal const string k_TileSizePrefix = "VRS_TILE_SIZE_"; //Field offset: 0x0
	internal const string k_DisableTexture2dXArray = "DISABLE_TEXTURE2D_X_ARRAY"; //Field offset: 0x0
	internal const string k_YFlip = "APPLY_Y_FLIP"; //Field offset: 0x0
	internal static readonly int s_ScaleBias; //Field offset: 0x0
	internal const string k_KernelTextureCopy = "TextureCopy"; //Field offset: 0x0
	internal const string k_KernelTextureReduce = "TextureReduce"; //Field offset: 0x0
	internal static readonly int s_MainTex; //Field offset: 0x4
	internal static readonly int s_MainTexLut; //Field offset: 0x8
	internal static readonly int s_ShadingRateNativeValues; //Field offset: 0xC
	internal static readonly int s_ShadingRateImage; //Field offset: 0x10
	internal static readonly int s_VisualizationLut; //Field offset: 0x14
	internal static readonly int s_VisualizationParams; //Field offset: 0x18

	private static VrsShaders() { }

}

