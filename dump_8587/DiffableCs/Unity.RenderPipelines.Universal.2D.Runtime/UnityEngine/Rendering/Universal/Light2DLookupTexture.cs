namespace UnityEngine.Rendering.Universal;

internal static class Light2DLookupTexture
{
	internal static readonly string k_LightLookupProperty; //Field offset: 0x0
	internal static readonly string k_FalloffLookupProperty; //Field offset: 0x8
	internal static readonly int k_LightLookupID; //Field offset: 0x10
	internal static readonly int k_FalloffLookupID; //Field offset: 0x14
	private static Texture2D s_PointLightLookupTexture; //Field offset: 0x18
	private static Texture2D s_FalloffLookupTexture; //Field offset: 0x20
	private static RTHandle m_LightLookupRTHandle; //Field offset: 0x28
	private static RTHandle m_FalloffRTHandle; //Field offset: 0x30

	private static Light2DLookupTexture() { }

	private static Texture2D CreateFalloffLookupTexture() { }

	private static Texture2D CreatePointLightLookupTexture() { }

	public static Texture GetFalloffLookupTexture() { }

	public static RTHandle GetFallOffLookupTexture_Rendergraph() { }

	public static Texture GetLightLookupTexture() { }

	public static RTHandle GetLightLookupTexture_Rendergraph() { }

	public static void Release() { }

}

