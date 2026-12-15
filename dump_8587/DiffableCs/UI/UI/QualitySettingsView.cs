namespace UI;

public class QualitySettingsView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private StepperView <AntiAliasingMode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private SliderView <RenderScale>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private StepperView <ShadowsQuality>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <AdditionalLights>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <AdditionalCastShadows>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <PostProcessing>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <VSync>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private StepperView <FrameRate>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <DepthOfField>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private SliderView <LODBias>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <LODCrossFade>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <HDR>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <HBAO>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private StepperView <GrassQuality>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private StepperView <GrassVisibleDistanceFactor>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private StepperView <WaterQuality>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ScreenSpaceReflections>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <AutoExposure>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <MotionBlur>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <UIBlur>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private StepperView <RenderersCullingPreset>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <FullScreen>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private StepperView <Resolution>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private StepperView <GraphicQuality>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private StepperView <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0xE0

	public private ToggleStateView AdditionalCastShadows
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView AdditionalLights
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StepperView AntiAliasingMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView AutoExposure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StepperView FrameRate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView FullScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StepperView GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StepperView GraphicQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StepperView GrassQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StepperView GrassVisibleDistanceFactor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView HBAO
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ToggleStateView HDR
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SliderView LODBias
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView MotionBlur
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView PostProcessing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StepperView RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SliderView RenderScale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StepperView Resolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView ScreenSpaceReflections
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private StepperView ShadowsQuality
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView UIBlur
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView VSync
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StepperView WaterQuality
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public QualitySettingsView() { }

	[CompilerGenerated]
	public ToggleStateView get_AdditionalCastShadows() { }

	[CompilerGenerated]
	public ToggleStateView get_AdditionalLights() { }

	[CompilerGenerated]
	public StepperView get_AntiAliasingMode() { }

	[CompilerGenerated]
	public ToggleStateView get_AutoExposure() { }

	[CompilerGenerated]
	public ToggleStateView get_DepthOfField() { }

	[CompilerGenerated]
	public StepperView get_FrameRate() { }

	[CompilerGenerated]
	public ToggleStateView get_FullScreen() { }

	[CompilerGenerated]
	public StepperView get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public StepperView get_GraphicQuality() { }

	[CompilerGenerated]
	public StepperView get_GrassQuality() { }

	[CompilerGenerated]
	public StepperView get_GrassVisibleDistanceFactor() { }

	[CompilerGenerated]
	public ToggleStateView get_HBAO() { }

	[CompilerGenerated]
	public ToggleStateView get_HDR() { }

	[CompilerGenerated]
	public SliderView get_LODBias() { }

	[CompilerGenerated]
	public ToggleStateView get_LODCrossFade() { }

	[CompilerGenerated]
	public ToggleStateView get_MotionBlur() { }

	[CompilerGenerated]
	public ToggleStateView get_PostProcessing() { }

	[CompilerGenerated]
	public StepperView get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public SliderView get_RenderScale() { }

	[CompilerGenerated]
	public StepperView get_Resolution() { }

	[CompilerGenerated]
	public ToggleStateView get_ScreenSpaceReflections() { }

	[CompilerGenerated]
	public StepperView get_ShadowsQuality() { }

	[CompilerGenerated]
	public ToggleStateView get_UIBlur() { }

	[CompilerGenerated]
	public ToggleStateView get_VSync() { }

	[CompilerGenerated]
	public StepperView get_WaterQuality() { }

	[CompilerGenerated]
	private void set_AdditionalCastShadows(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_AdditionalLights(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_AntiAliasingMode(StepperView value) { }

	[CompilerGenerated]
	private void set_AutoExposure(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_DepthOfField(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_FrameRate(StepperView value) { }

	[CompilerGenerated]
	private void set_FullScreen(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_GlobalTextureMipmapLimit(StepperView value) { }

	[CompilerGenerated]
	private void set_GraphicQuality(StepperView value) { }

	[CompilerGenerated]
	private void set_GrassQuality(StepperView value) { }

	[CompilerGenerated]
	private void set_GrassVisibleDistanceFactor(StepperView value) { }

	[CompilerGenerated]
	private void set_HBAO(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_HDR(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_LODBias(SliderView value) { }

	[CompilerGenerated]
	private void set_LODCrossFade(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_MotionBlur(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_PostProcessing(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_RenderersCullingPreset(StepperView value) { }

	[CompilerGenerated]
	private void set_RenderScale(SliderView value) { }

	[CompilerGenerated]
	private void set_Resolution(StepperView value) { }

	[CompilerGenerated]
	private void set_ScreenSpaceReflections(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_ShadowsQuality(StepperView value) { }

	[CompilerGenerated]
	private void set_UIBlur(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_VSync(ToggleStateView value) { }

	[CompilerGenerated]
	private void set_WaterQuality(StepperView value) { }

}

