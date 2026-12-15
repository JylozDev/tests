namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
[NativeHeader("Runtime/Camera/RenderSettings.h")]
[StaticAccessor("GetRenderSettings()", StaticAccessorType::Dot (0))]
public sealed class RenderSettings : object
{

	public static Color ambientEquatorColor
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	public static Color ambientGroundColor
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	public static float ambientIntensity
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	[NativeProperty("AmbientSkyColor")]
	public static Color ambientLight
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	public static AmbientMode ambientMode
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static SphericalHarmonicsL2 ambientProbe
	{
		[NativeMethod("GetFinalAmbientProbe")]
		 get { } //Length: 89
		 set { } //Length: 51
	}

	[Obsolete("Use RenderSettings.ambientIntensity instead (UnityUpgradable) -> ambientIntensity", False)]
	public static float ambientSkyboxAmount
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static Color ambientSkyColor
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	[Obsolete("RenderSettings.customReflection has been deprecated in favor of RenderSettings.customReflectionTexture.", False)]
	public static Cubemap customReflection
	{
		 get { } //Length: 224
		[NativeThrows]
		 set { } //Length: 107
	}

	[NativeProperty("CustomReflection")]
	public static Texture customReflectionTexture
	{
		 get { } //Length: 84
		[NativeThrows]
		 set { } //Length: 107
	}

	[NativeProperty("GeneratedSkyboxReflection")]
	internal static Cubemap defaultReflection
	{
		internal get { } //Length: 84
	}

	public static DefaultReflectionMode defaultReflectionMode
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static int defaultReflectionResolution
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static float flareFadeSpeed
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static float flareStrength
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	[NativeProperty("UseFog")]
	public static bool fog
	{
		 get { } //Length: 42
		 set { } //Length: 51
	}

	public static Color fogColor
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	public static float fogDensity
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	[NativeProperty("LinearFogEnd")]
	public static float fogEndDistance
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static FogMode fogMode
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	[NativeProperty("LinearFogStart")]
	public static float fogStartDistance
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static float haloStrength
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	internal static Texture2D haloTexture
	{
		internal get { } //Length: 84
		internal set { } //Length: 107
	}

	public static int reflectionBounces
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static float reflectionIntensity
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	[NativeProperty("SkyboxMaterial")]
	public static Material skybox
	{
		 get { } //Length: 84
		 set { } //Length: 107
	}

	[NativeProperty("DefaultSpotCookie")]
	internal static Texture2D spotCookieTexture
	{
		internal get { } //Length: 84
		internal set { } //Length: 107
	}

	public static Color subtractiveShadowColor
	{
		 get { } //Length: 60
		 set { } //Length: 51
	}

	public static Light sun
	{
		 get { } //Length: 84
		 set { } //Length: 107
	}

	private RenderSettings() { }

	public static Color get_ambientEquatorColor() { }

	private static void get_ambientEquatorColor_Injected(out Color ret) { }

	public static Color get_ambientGroundColor() { }

	private static void get_ambientGroundColor_Injected(out Color ret) { }

	public static float get_ambientIntensity() { }

	public static Color get_ambientLight() { }

	private static void get_ambientLight_Injected(out Color ret) { }

	public static AmbientMode get_ambientMode() { }

	[NativeMethod("GetFinalAmbientProbe")]
	public static SphericalHarmonicsL2 get_ambientProbe() { }

	private static void get_ambientProbe_Injected(out SphericalHarmonicsL2 ret) { }

	public static float get_ambientSkyboxAmount() { }

	public static Color get_ambientSkyColor() { }

	private static void get_ambientSkyColor_Injected(out Color ret) { }

	public static Cubemap get_customReflection() { }

	public static Texture get_customReflectionTexture() { }

	private static IntPtr get_customReflectionTexture_Injected() { }

	internal static Cubemap get_defaultReflection() { }

	private static IntPtr get_defaultReflection_Injected() { }

	public static DefaultReflectionMode get_defaultReflectionMode() { }

	public static int get_defaultReflectionResolution() { }

	public static float get_flareFadeSpeed() { }

	public static float get_flareStrength() { }

	public static bool get_fog() { }

	public static Color get_fogColor() { }

	private static void get_fogColor_Injected(out Color ret) { }

	public static float get_fogDensity() { }

	public static float get_fogEndDistance() { }

	public static FogMode get_fogMode() { }

	public static float get_fogStartDistance() { }

	public static float get_haloStrength() { }

	internal static Texture2D get_haloTexture() { }

	private static IntPtr get_haloTexture_Injected() { }

	public static int get_reflectionBounces() { }

	public static float get_reflectionIntensity() { }

	public static Material get_skybox() { }

	private static IntPtr get_skybox_Injected() { }

	internal static Texture2D get_spotCookieTexture() { }

	private static IntPtr get_spotCookieTexture_Injected() { }

	public static Color get_subtractiveShadowColor() { }

	private static void get_subtractiveShadowColor_Injected(out Color ret) { }

	public static Light get_sun() { }

	private static IntPtr get_sun_Injected() { }

	[FreeFunction("GetRenderSettings")]
	internal static object GetRenderSettings() { }

	private static IntPtr GetRenderSettings_Injected() { }

	[StaticAccessor("RenderSettingsScripting", StaticAccessorType::DoubleColon (2))]
	internal static void Reset() { }

	public static void set_ambientEquatorColor(Color value) { }

	private static void set_ambientEquatorColor_Injected(in Color value) { }

	public static void set_ambientGroundColor(Color value) { }

	private static void set_ambientGroundColor_Injected(in Color value) { }

	public static void set_ambientIntensity(float value) { }

	public static void set_ambientLight(Color value) { }

	private static void set_ambientLight_Injected(in Color value) { }

	public static void set_ambientMode(AmbientMode value) { }

	public static void set_ambientProbe(SphericalHarmonicsL2 value) { }

	private static void set_ambientProbe_Injected(in SphericalHarmonicsL2 value) { }

	public static void set_ambientSkyboxAmount(float value) { }

	public static void set_ambientSkyColor(Color value) { }

	private static void set_ambientSkyColor_Injected(in Color value) { }

	[NativeThrows]
	public static void set_customReflection(Cubemap value) { }

	[NativeThrows]
	public static void set_customReflectionTexture(Texture value) { }

	private static void set_customReflectionTexture_Injected(IntPtr value) { }

	public static void set_defaultReflectionMode(DefaultReflectionMode value) { }

	public static void set_defaultReflectionResolution(int value) { }

	public static void set_flareFadeSpeed(float value) { }

	public static void set_flareStrength(float value) { }

	public static void set_fog(bool value) { }

	public static void set_fogColor(Color value) { }

	private static void set_fogColor_Injected(in Color value) { }

	public static void set_fogDensity(float value) { }

	public static void set_fogEndDistance(float value) { }

	public static void set_fogMode(FogMode value) { }

	public static void set_fogStartDistance(float value) { }

	public static void set_haloStrength(float value) { }

	internal static void set_haloTexture(Texture2D value) { }

	private static void set_haloTexture_Injected(IntPtr value) { }

	public static void set_reflectionBounces(int value) { }

	public static void set_reflectionIntensity(float value) { }

	public static void set_skybox(Material value) { }

	private static void set_skybox_Injected(IntPtr value) { }

	internal static void set_spotCookieTexture(Texture2D value) { }

	private static void set_spotCookieTexture_Injected(IntPtr value) { }

	public static void set_subtractiveShadowColor(Color value) { }

	private static void set_subtractiveShadowColor_Injected(in Color value) { }

	public static void set_sun(Light value) { }

	private static void set_sun_Injected(IntPtr value) { }

}

