namespace Game.Global.Settings;

[CreateAssetMenu(fileName = "SettingsPreset", menuName = "ScriptableObjects/Settings/GraphicsPreset")]
public class GraphicsSettingsPreset : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private AnisotropicFiltering <AnisotropicFiltering>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<AntialiasingDescription> <Antialiasing>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Range(0.5, 2)]
	[SerializeField]
	private float <RenderScale>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<ShadowQualityPresetDescription> <ShadowQualityPreset>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <AdditionalLights>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <AdditionalShadows>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[SerializeField]
	private bool <Postprocessing>k__BackingField; //Field offset: 0x3A
	[CompilerGenerated]
	[SerializeField]
	private FrameRateSetting <FrameRate>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private bool <VSync>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <DepthOfField>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	[Range(0.7, 2)]
	[SerializeField]
	private float <LODBias>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private bool <LODCrossFade>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private bool <HDR>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	[SerializeField]
	private bool <HBAO>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<GrassQualityPresetDescription> <GrassQualityPreset>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<GrassVisibleDistanceDescription> <GrassVisibleDistanceFactorPreset>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<WaterQualityPresetDescription> <WaterQualityPresetDescription>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <ScreenSpaceReflections>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private bool <AutoExposure>k__BackingField; //Field offset: 0x69
	[CompilerGenerated]
	[SerializeField]
	private bool <MotionBlur>k__BackingField; //Field offset: 0x6A
	[CompilerGenerated]
	[SerializeField]
	private bool <UIBlur>k__BackingField; //Field offset: 0x6B
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<RenderersCullingPresetDescription> <RenderersCullingPreset>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private int <StreamingMipmapsMemoryBudgetLowMemory>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private int <StreamingMipmapsMemoryBudgetHighMemory>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private GlobalTextureMipmapLimitSetting <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0x80

	public private bool AdditionalLights
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool AdditionalShadows
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private AnisotropicFiltering AnisotropicFiltering
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<AntialiasingDescription> Antialiasing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool AutoExposure
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private FrameRateSetting FrameRate
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private GlobalTextureMipmapLimitSetting GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private IdentifiedProperty<GrassQualityPresetDescription> GrassQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool HBAO
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool HDR
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float LODBias
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool MotionBlur
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool Postprocessing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<RenderersCullingPresetDescription> RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float RenderScale
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool ScreenSpaceReflections
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<ShadowQualityPresetDescription> ShadowQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private int StreamingMipmapsMemoryBudgetHighMemory
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private int StreamingMipmapsMemoryBudgetLowMemory
	{
		[CompilerGenerated]
		private get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool UIBlur
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool VSync
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<WaterQualityPresetDescription> WaterQualityPresetDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GraphicsSettingsPreset() { }

	[CompilerGenerated]
	public bool get_AdditionalLights() { }

	[CompilerGenerated]
	public bool get_AdditionalShadows() { }

	[CompilerGenerated]
	public AnisotropicFiltering get_AnisotropicFiltering() { }

	[CompilerGenerated]
	public IdentifiedProperty<AntialiasingDescription> get_Antialiasing() { }

	[CompilerGenerated]
	public bool get_AutoExposure() { }

	[CompilerGenerated]
	public bool get_DepthOfField() { }

	[CompilerGenerated]
	public FrameRateSetting get_FrameRate() { }

	[CompilerGenerated]
	public GlobalTextureMipmapLimitSetting get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public IdentifiedProperty<GrassQualityPresetDescription> get_GrassQualityPreset() { }

	[CompilerGenerated]
	public IdentifiedProperty<GrassVisibleDistanceDescription> get_GrassVisibleDistanceFactorPreset() { }

	[CompilerGenerated]
	public bool get_HBAO() { }

	[CompilerGenerated]
	public bool get_HDR() { }

	[CompilerGenerated]
	public float get_LODBias() { }

	[CompilerGenerated]
	public bool get_LODCrossFade() { }

	[CompilerGenerated]
	public bool get_MotionBlur() { }

	[CompilerGenerated]
	public bool get_Postprocessing() { }

	[CompilerGenerated]
	public IdentifiedProperty<RenderersCullingPresetDescription> get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public float get_RenderScale() { }

	[CompilerGenerated]
	public bool get_ScreenSpaceReflections() { }

	[CompilerGenerated]
	public IdentifiedProperty<ShadowQualityPresetDescription> get_ShadowQualityPreset() { }

	[CompilerGenerated]
	private int get_StreamingMipmapsMemoryBudgetHighMemory() { }

	[CompilerGenerated]
	private int get_StreamingMipmapsMemoryBudgetLowMemory() { }

	[CompilerGenerated]
	public bool get_UIBlur() { }

	[CompilerGenerated]
	public bool get_VSync() { }

	[CompilerGenerated]
	public IdentifiedProperty<WaterQualityPresetDescription> get_WaterQualityPresetDescription() { }

	public int GetStreamingMipmapsMemoryBudget() { }

	[CompilerGenerated]
	private void set_AdditionalLights(bool value) { }

	[CompilerGenerated]
	private void set_AdditionalShadows(bool value) { }

	[CompilerGenerated]
	private void set_AnisotropicFiltering(AnisotropicFiltering value) { }

	[CompilerGenerated]
	private void set_Antialiasing(IdentifiedProperty<AntialiasingDescription> value) { }

	[CompilerGenerated]
	private void set_AutoExposure(bool value) { }

	[CompilerGenerated]
	private void set_DepthOfField(bool value) { }

	[CompilerGenerated]
	private void set_FrameRate(FrameRateSetting value) { }

	[CompilerGenerated]
	private void set_GlobalTextureMipmapLimit(GlobalTextureMipmapLimitSetting value) { }

	[CompilerGenerated]
	private void set_GrassQualityPreset(IdentifiedProperty<GrassQualityPresetDescription> value) { }

	[CompilerGenerated]
	private void set_GrassVisibleDistanceFactorPreset(IdentifiedProperty<GrassVisibleDistanceDescription> value) { }

	[CompilerGenerated]
	private void set_HBAO(bool value) { }

	[CompilerGenerated]
	private void set_HDR(bool value) { }

	[CompilerGenerated]
	private void set_LODBias(float value) { }

	[CompilerGenerated]
	private void set_LODCrossFade(bool value) { }

	[CompilerGenerated]
	private void set_MotionBlur(bool value) { }

	[CompilerGenerated]
	private void set_Postprocessing(bool value) { }

	[CompilerGenerated]
	private void set_RenderersCullingPreset(IdentifiedProperty<RenderersCullingPresetDescription> value) { }

	[CompilerGenerated]
	private void set_RenderScale(float value) { }

	[CompilerGenerated]
	private void set_ScreenSpaceReflections(bool value) { }

	[CompilerGenerated]
	private void set_ShadowQualityPreset(IdentifiedProperty<ShadowQualityPresetDescription> value) { }

	[CompilerGenerated]
	private void set_StreamingMipmapsMemoryBudgetHighMemory(int value) { }

	[CompilerGenerated]
	private void set_StreamingMipmapsMemoryBudgetLowMemory(int value) { }

	[CompilerGenerated]
	private void set_UIBlur(bool value) { }

	[CompilerGenerated]
	private void set_VSync(bool value) { }

	[CompilerGenerated]
	private void set_WaterQualityPresetDescription(IdentifiedProperty<WaterQualityPresetDescription> value) { }

}

