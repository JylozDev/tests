namespace UnityEngine.Rendering.Universal;

public static class LightCookieManagerExtension
{
	private static Cubemap _whiteCubemap; //Field offset: 0x0

	public static Texture GetWhiteCookie(LightType lightType) { }

	private static bool LightTypeSupportedByLightCookieManager(LightType lightType) { }

	public static bool SkipLightsWithNullCookie(Light light) { }

}

