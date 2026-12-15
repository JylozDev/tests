namespace Analytics.Performance;

public class GraphicsSettingsPerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly float <RenderScale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <ShadowsQualityPresetId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <AdditionalLights>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <AdditionalShadows>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private readonly bool <Postprocessing>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	private readonly bool <VSync>k__BackingField; //Field offset: 0x4B
	[CompilerGenerated]
	private readonly int <FrameRate>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly bool <DepthOfField>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly float <LODBias>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly bool <LODCrossFade>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <HDR>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	private readonly bool <HBAO>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private readonly string <GrassQualityPreset>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly string <GrassVisibleDistanceFactorPreset>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly string <WaterQualityPreset>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly bool <ScreenSpaceReflections>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly bool <AutoExposure>k__BackingField; //Field offset: 0x79
	[CompilerGenerated]
	private readonly bool <MotionBlur>k__BackingField; //Field offset: 0x7A
	[CompilerGenerated]
	private readonly bool <UIBlur>k__BackingField; //Field offset: 0x7B
	[CompilerGenerated]
	private readonly bool <FullScreen>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private readonly int <Width>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly int <Height>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly string <SettingQuality>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly string <AnisotropicFiltering>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly int <StreamingMipmapsMemoryBudget>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly string <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly string <RenderersCullingPreset>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly string <AntiAliasingMode>k__BackingField; //Field offset: 0xB0

	[JsonPropertyName("additional_lights")]
	public bool AdditionalLights
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("additional_shadows")]
	public bool AdditionalShadows
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("anisotropic_filtering")]
	public string AnisotropicFiltering
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[JsonPropertyName("anti_aliasing_mode")]
	public string AntiAliasingMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[JsonPropertyName("auto_exposure")]
	public bool AutoExposure
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("depth_of_field")]
	public bool DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("frame_rate")]
	public int FrameRate
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("full_screen")]
	public bool FullScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("global_texture_mipmap_limit")]
	public string GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[JsonPropertyName("grass_quality_preset")]
	public string GrassQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("grass_visible_distance_factor_preset")]
	public string GrassVisibleDistanceFactorPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("hbao")]
	public bool HBAO
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("hdr")]
	public bool HDR
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("resolution_height")]
	public int Height
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[JsonPropertyName("lod_bias")]
	public float LODBias
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("lod_cross_fade")]
	public bool LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("motion_blur")]
	public bool MotionBlur
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("postprocessing")]
	public bool Postprocessing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("renderers_culling_preset")]
	public string RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[JsonPropertyName("render_scale")]
	public float RenderScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("screen_space_reflections")]
	public bool ScreenSpaceReflections
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("setting_quality")]
	public string SettingQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[JsonPropertyName("shadows_quality_preset_id")]
	public string ShadowsQualityPresetId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("streaming_mipmaps_memory_budget")]
	public int StreamingMipmapsMemoryBudget
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	[JsonPropertyName("ui_blur")]
	public bool UIBlur
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("vsync")]
	public bool VSync
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("water_quality_preset")]
	public string WaterQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("resolution_width")]
	public int Width
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public GraphicsSettingsPerformanceRequest() { }

	[CompilerGenerated]
	public bool get_AdditionalLights() { }

	[CompilerGenerated]
	public bool get_AdditionalShadows() { }

	[CompilerGenerated]
	public string get_AnisotropicFiltering() { }

	[CompilerGenerated]
	public string get_AntiAliasingMode() { }

	[CompilerGenerated]
	public bool get_AutoExposure() { }

	[CompilerGenerated]
	public bool get_DepthOfField() { }

	[CompilerGenerated]
	public int get_FrameRate() { }

	[CompilerGenerated]
	public bool get_FullScreen() { }

	[CompilerGenerated]
	public string get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public string get_GrassQualityPreset() { }

	[CompilerGenerated]
	public string get_GrassVisibleDistanceFactorPreset() { }

	[CompilerGenerated]
	public bool get_HBAO() { }

	[CompilerGenerated]
	public bool get_HDR() { }

	[CompilerGenerated]
	public int get_Height() { }

	[CompilerGenerated]
	public float get_LODBias() { }

	[CompilerGenerated]
	public bool get_LODCrossFade() { }

	[CompilerGenerated]
	public bool get_MotionBlur() { }

	[CompilerGenerated]
	public bool get_Postprocessing() { }

	[CompilerGenerated]
	public string get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public float get_RenderScale() { }

	[CompilerGenerated]
	public bool get_ScreenSpaceReflections() { }

	[CompilerGenerated]
	public string get_SettingQuality() { }

	[CompilerGenerated]
	public string get_ShadowsQualityPresetId() { }

	[CompilerGenerated]
	public int get_StreamingMipmapsMemoryBudget() { }

	[CompilerGenerated]
	public bool get_UIBlur() { }

	[CompilerGenerated]
	public bool get_VSync() { }

	[CompilerGenerated]
	public string get_WaterQualityPreset() { }

	[CompilerGenerated]
	public int get_Width() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_AdditionalLights(bool value) { }

	[CompilerGenerated]
	public void set_AdditionalShadows(bool value) { }

	[CompilerGenerated]
	public void set_AnisotropicFiltering(string value) { }

	[CompilerGenerated]
	public void set_AntiAliasingMode(string value) { }

	[CompilerGenerated]
	public void set_AutoExposure(bool value) { }

	[CompilerGenerated]
	public void set_DepthOfField(bool value) { }

	[CompilerGenerated]
	public void set_FrameRate(int value) { }

	[CompilerGenerated]
	public void set_FullScreen(bool value) { }

	[CompilerGenerated]
	public void set_GlobalTextureMipmapLimit(string value) { }

	[CompilerGenerated]
	public void set_GrassQualityPreset(string value) { }

	[CompilerGenerated]
	public void set_GrassVisibleDistanceFactorPreset(string value) { }

	[CompilerGenerated]
	public void set_HBAO(bool value) { }

	[CompilerGenerated]
	public void set_HDR(bool value) { }

	[CompilerGenerated]
	public void set_Height(int value) { }

	[CompilerGenerated]
	public void set_LODBias(float value) { }

	[CompilerGenerated]
	public void set_LODCrossFade(bool value) { }

	[CompilerGenerated]
	public void set_MotionBlur(bool value) { }

	[CompilerGenerated]
	public void set_Postprocessing(bool value) { }

	[CompilerGenerated]
	public void set_RenderersCullingPreset(string value) { }

	[CompilerGenerated]
	public void set_RenderScale(float value) { }

	[CompilerGenerated]
	public void set_ScreenSpaceReflections(bool value) { }

	[CompilerGenerated]
	public void set_SettingQuality(string value) { }

	[CompilerGenerated]
	public void set_ShadowsQualityPresetId(string value) { }

	[CompilerGenerated]
	public void set_StreamingMipmapsMemoryBudget(int value) { }

	[CompilerGenerated]
	public void set_UIBlur(bool value) { }

	[CompilerGenerated]
	public void set_VSync(bool value) { }

	[CompilerGenerated]
	public void set_WaterQualityPreset(string value) { }

	[CompilerGenerated]
	public void set_Width(int value) { }

}

