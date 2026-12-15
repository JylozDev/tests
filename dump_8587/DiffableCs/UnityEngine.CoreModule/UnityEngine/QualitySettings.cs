namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[StaticAccessor("GetQualitySettings()", StaticAccessorType::Dot (0))]
public sealed class QualitySettings : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Int32, Int32> activeQualityLevelChanged; //Field offset: 0x0

	public static ColorSpace activeColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 42
	}

	[NativeProperty("AnisotropicTextures")]
	public static AnisotropicFiltering anisotropicFiltering
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static int antiAliasing
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static bool billboardsFaceCameraPosition
	{
		 get { } //Length: 42
	}

	public static ColorSpace desiredColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		 get { } //Length: 42
	}

	public static bool enableLODCrossFade
	{
		 get { } //Length: 42
		 set { } //Length: 51
	}

	public static int globalTextureMipmapLimit
	{
		 set { } //Length: 49
	}

	[NativeName("RenderPipeline")]
	private static ScriptableObject INTERNAL_renderPipeline
	{
		private get { } //Length: 84
		private set { } //Length: 107
	}

	[NativeProperty("LODBias")]
	public static float lodBias
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static int maximumLODLevel
	{
		 get { } //Length: 42
	}

	[NativeProperty("MeshLODThreshold")]
	public static float meshLodThreshold
	{
		 get { } //Length: 42
	}

	public static int pixelLightCount
	{
		 get { } //Length: 42
		 set { } //Length: 49
	}

	public static RenderPipelineAsset renderPipeline
	{
		 get { } //Length: 183
		 set { } //Length: 166
	}

	[NativeProperty("ShadowmaskMode")]
	public static ShadowmaskMode shadowmaskMode
	{
		 get { } //Length: 42
	}

	public static SkinWeights skinWeights
	{
		[NativeThrows]
		 set { } //Length: 49
	}

	public static float streamingMipmapsMemoryBudget
	{
		 get { } //Length: 42
		 set { } //Length: 58
	}

	public static int vSyncCount
	{
		 set { } //Length: 49
	}

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_activeColorSpace() { }

	public static AnisotropicFiltering get_anisotropicFiltering() { }

	public static int get_antiAliasing() { }

	public static bool get_billboardsFaceCameraPosition() { }

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	public static ColorSpace get_desiredColorSpace() { }

	public static bool get_enableLODCrossFade() { }

	private static ScriptableObject get_INTERNAL_renderPipeline() { }

	private static IntPtr get_INTERNAL_renderPipeline_Injected() { }

	public static float get_lodBias() { }

	public static int get_maximumLODLevel() { }

	public static float get_meshLodThreshold() { }

	public static int get_pixelLightCount() { }

	public static RenderPipelineAsset get_renderPipeline() { }

	public static ShadowmaskMode get_shadowmaskMode() { }

	public static float get_streamingMipmapsMemoryBudget() { }

	[RequiredByNativeCode]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	public static void set_anisotropicFiltering(AnisotropicFiltering value) { }

	public static void set_antiAliasing(int value) { }

	public static void set_enableLODCrossFade(bool value) { }

	public static void set_globalTextureMipmapLimit(int value) { }

	private static void set_INTERNAL_renderPipeline(ScriptableObject value) { }

	private static void set_INTERNAL_renderPipeline_Injected(IntPtr value) { }

	public static void set_lodBias(float value) { }

	public static void set_pixelLightCount(int value) { }

	public static void set_renderPipeline(RenderPipelineAsset value) { }

	[NativeThrows]
	public static void set_skinWeights(SkinWeights value) { }

	public static void set_streamingMipmapsMemoryBudget(float value) { }

	public static void set_vSyncCount(int value) { }

	[NativeName("SetTextureMipmapLimitSettings")]
	[NativeThrows]
	public static void SetTextureMipmapLimitSettings(string groupName, TextureMipmapLimitSettings textureMipmapLimitSettings) { }

	private static void SetTextureMipmapLimitSettings_Injected(ref ManagedSpanWrapper groupName, in TextureMipmapLimitSettings textureMipmapLimitSettings) { }

}

