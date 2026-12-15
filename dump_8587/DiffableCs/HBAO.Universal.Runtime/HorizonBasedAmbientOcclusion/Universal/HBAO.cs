namespace HorizonBasedAmbientOcclusion.Universal;

[ExecuteInEditMode]
[VolumeComponentMenu("Lighting/HBAO")]
public class HBAO : VolumeComponent, IPostProcessComponent
{
	internal class AOSettings : SettingsGroup
	{

		public AOSettings() { }

	}

	internal class BlurSettings : SettingsGroup
	{

		public BlurSettings() { }

	}

	internal enum BlurType : int
	{
		None = 0,
		Narrow = 1,
		Medium = 2,
		Wide = 3,
		ExtraWide = 4,
	}

	internal sealed class BlurTypeParameter : VolumeParameter<BlurType>
	{

		public BlurTypeParameter(BlurType value, bool overrideState = false) { }

	}

	internal class ColorBleedingSettings : SettingsGroup
	{

		public ColorBleedingSettings() { }

	}

	internal enum DebugMode : int
	{
		Disabled = 0,
		AOOnly = 1,
		ColorBleedingOnly = 2,
		SplitWithoutAOAndWithAO = 3,
		SplitWithAOAndAOOnly = 4,
		SplitWithoutAOAndAOOnly = 5,
		ViewNormals = 6,
	}

	internal sealed class DebugModeParameter : VolumeParameter<DebugMode>
	{

		public DebugModeParameter(DebugMode value, bool overrideState = false) { }

	}

	internal enum Deinterleaving : int
	{
		Disabled = 0,
		x4 = 1,
	}

	internal sealed class DeinterleavingParameter : VolumeParameter<Deinterleaving>
	{

		public DeinterleavingParameter(Deinterleaving value, bool overrideState = false) { }

	}

	internal class GeneralSettings : SettingsGroup
	{

		public GeneralSettings() { }

	}

	internal sealed class MinMaxFloatParameter : VolumeParameter<Vector2>
	{
		public float min; //Field offset: 0x20
		public float max; //Field offset: 0x24

		public MinMaxFloatParameter(Vector2 value, float min, float max, bool overrideState = false) { }

	}

	internal enum Mode : int
	{
		Normal = 0,
		LitAO = 1,
	}

	internal sealed class ModeParameter : VolumeParameter<Mode>
	{

		public ModeParameter(Mode value, bool overrideState = false) { }

	}

	internal enum NoiseType : int
	{
		Dither = 0,
		InterleavedGradientNoise = 1,
		SpatialDistribution = 2,
	}

	internal sealed class NoiseTypeParameter : VolumeParameter<NoiseType>
	{

		public NoiseTypeParameter(NoiseType value, bool overrideState = false) { }

	}

	[AttributeUsage(AttributeTargets::Field (256))]
	internal class ParameterDisplayName : Attribute
	{
		public string name; //Field offset: 0x10

		public ParameterDisplayName(string name) { }

	}

	internal enum PerPixelNormals : int
	{
		Reconstruct2Samples = 0,
		Reconstruct4Samples = 1,
		Camera = 2,
	}

	internal sealed class PerPixelNormalsParameter : VolumeParameter<PerPixelNormals>
	{

		public PerPixelNormalsParameter(PerPixelNormals value, bool overrideState = false) { }

	}

	internal enum Preset : int
	{
		FastestPerformance = 0,
		FastPerformance = 1,
		Normal = 2,
		HighQuality = 3,
		HighestQuality = 4,
		Custom = 5,
	}

	internal sealed class PresetParameter : VolumeParameter<Preset>
	{

		public PresetParameter(Preset value, bool overrideState = false) { }

	}

	internal class Presets : SettingsGroup
	{

		public Presets() { }

	}

	internal enum Quality : int
	{
		Lowest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Highest = 4,
	}

	internal sealed class QualityParameter : VolumeParameter<Quality>
	{

		public QualityParameter(Quality value, bool overrideState = false) { }

	}

	internal enum RenderingPath : int
	{
		Forward = 0,
		Deferred = 1,
	}

	internal sealed class RenderingPathParameter : VolumeParameter<RenderingPath>
	{

		public RenderingPathParameter(RenderingPath value, bool overrideState = false) { }

	}

	internal enum Resolution : int
	{
		Full = 0,
		Half = 1,
	}

	internal sealed class ResolutionParameter : VolumeParameter<Resolution>
	{

		public ResolutionParameter(Resolution value, bool overrideState = false) { }

	}

	[AttributeUsage(AttributeTargets::Field (256))]
	internal class SettingsGroup : Attribute
	{
		public bool isExpanded; //Field offset: 0x10

		public SettingsGroup() { }

	}

	internal class TemporalFilterSettings : SettingsGroup
	{

		public TemporalFilterSettings() { }

	}

	internal enum VarianceClipping : int
	{
		Disabled = 0,
		_4Tap = 1,
		_8Tap = 2,
	}

	internal sealed class VarianceClippingParameter : VolumeParameter<VarianceClipping>
	{

		public VarianceClippingParameter(VarianceClipping value, bool overrideState = false) { }

	}

	[Presets]
	public PresetParameter preset; //Field offset: 0x38
	[GeneralSettings]
	[Space(6)]
	[Tooltip("The mode of the AO.")]
	public ModeParameter mode; //Field offset: 0x40
	[GeneralSettings]
	[Space(6)]
	[Tooltip("The rendering path used for AO. Temporary settings as for now rendering path is internal to renderer settings.")]
	public RenderingPathParameter renderingPath; //Field offset: 0x48
	[GeneralSettings]
	[Space(6)]
	[Tooltip("The quality of the AO.")]
	public QualityParameter quality; //Field offset: 0x50
	[GeneralSettings]
	[Tooltip("The deinterleaving factor.")]
	public DeinterleavingParameter deinterleaving; //Field offset: 0x58
	[GeneralSettings]
	[Tooltip("The resolution at which the AO is calculated.")]
	public ResolutionParameter resolution; //Field offset: 0x60
	[GeneralSettings]
	[Space(10)]
	[Tooltip("The type of noise to use.")]
	public NoiseTypeParameter noiseType; //Field offset: 0x68
	[GeneralSettings]
	[Space(10)]
	[Tooltip("The debug mode actually displayed on screen.")]
	public DebugModeParameter debugMode; //Field offset: 0x70
	[AOSettings]
	[Space(6)]
	[Tooltip("AO radius: this is the distance outside which occluders are ignored.")]
	public ClampedFloatParameter radius; //Field offset: 0x78
	[AOSettings]
	[Tooltip("Maximum radius in pixels: this prevents the radius to grow too much with close-up object and impact on performances.")]
	public ClampedFloatParameter maxRadiusPixels; //Field offset: 0x80
	[AOSettings]
	[Tooltip("For low-tessellated geometry, occlusion variations tend to appear at creases and ridges, which betray the underlying tessellation. To remove these artifacts, we use an angle bias parameter which restricts the hemisphere.")]
	public ClampedFloatParameter bias; //Field offset: 0x88
	[AOSettings]
	[Tooltip("This value allows to scale up the ambient occlusion values.")]
	public ClampedFloatParameter intensity; //Field offset: 0x90
	[AOSettings]
	[Tooltip("Enable/disable MultiBounce approximation.")]
	public BoolParameter useMultiBounce; //Field offset: 0x98
	[AOSettings]
	[Tooltip("MultiBounce approximation influence.")]
	public ClampedFloatParameter multiBounceInfluence; //Field offset: 0xA0
	[AOSettings]
	[Tooltip("How much AO affect direct lighting.")]
	public ClampedFloatParameter directLightingStrength; //Field offset: 0xA8
	[AOSettings]
	[Tooltip("The amount of AO offscreen samples are contributing.")]
	public ClampedFloatParameter offscreenSamplesContribution; //Field offset: 0xB0
	[AOSettings]
	[Space(10)]
	[Tooltip("The max distance to display AO.")]
	public FloatParameter maxDistance; //Field offset: 0xB8
	[AOSettings]
	[Tooltip("The distance before max distance at which AO start to decrease.")]
	public FloatParameter distanceFalloff; //Field offset: 0xC0
	[AOSettings]
	[Space(10)]
	[Tooltip("The type of per pixel normals to use.")]
	public PerPixelNormalsParameter perPixelNormals; //Field offset: 0xC8
	[AOSettings]
	[Space(10)]
	[Tooltip("This setting allow you to set the base color if the AO, the alpha channel value is unused.")]
	public ColorParameter baseColor; //Field offset: 0xD0
	[ParameterDisplayName("Enabled")]
	[Space(6)]
	[TemporalFilterSettings]
	public BoolParameter temporalFilterEnabled; //Field offset: 0xD8
	[TemporalFilterSettings]
	[Tooltip("The type of variance clipping to use.")]
	public VarianceClippingParameter varianceClipping; //Field offset: 0xE0
	[BlurSettings]
	[ParameterDisplayName("Type")]
	[Space(6)]
	[Tooltip("The type of blur to use.")]
	public BlurTypeParameter blurType; //Field offset: 0xE8
	[BlurSettings]
	[Space(10)]
	[Tooltip("This parameter controls the depth-dependent weight of the bilateral filter, to avoid bleeding across edges. A zero sharpness is a pure Gaussian blur. Increasing the blur sharpness removes bleeding by using lower weights for samples with large depth delta from the current pixel.")]
	public ClampedFloatParameter sharpness; //Field offset: 0xF0
	[ColorBleedingSettings]
	[ParameterDisplayName("Enabled")]
	[Space(6)]
	public BoolParameter colorBleedingEnabled; //Field offset: 0xF8
	[ColorBleedingSettings]
	[Space(10)]
	[Tooltip("This value allows to control the saturation of the color bleeding.")]
	public ClampedFloatParameter saturation; //Field offset: 0x100
	[ColorBleedingSettings]
	[Tooltip("Use masking on emissive pixels")]
	public ClampedFloatParameter brightnessMask; //Field offset: 0x108
	[ColorBleedingSettings]
	[Tooltip("Brightness level where masking starts/ends")]
	public MinMaxFloatParameter brightnessMaskRange; //Field offset: 0x110

	public HBAO() { }

	public void ApplyPreset(Preset preset) { }

	public void EnableColorBleeding(bool enabled = true) { }

	public void EnableHBAO(bool enable) { }

	public void EnableMultiBounce(bool enabled = true) { }

	public void EnableTemporalFilter(bool enabled = true) { }

	public float GetAoBias() { }

	public Color GetAoColor() { }

	public float GetAoDistanceFalloff() { }

	public float GetAoIntensity() { }

	public float GetAoMaxDistance() { }

	public float GetAoMaxRadiusPixels() { }

	public float GetAoMultiBounceInfluence() { }

	public float GetAoOffscreenSamplesContribution() { }

	public PerPixelNormals GetAoPerPixelNormals() { }

	public float GetAoRadius() { }

	public float GetBlurSharpness() { }

	public BlurType GetBlurType() { }

	public float GetColorBleedingBrightnessMask() { }

	public Vector2 GetColorBleedingBrightnessMaskRange() { }

	public float GetColorBleedingSaturation() { }

	public Preset GetCurrentPreset() { }

	public DebugMode GetDebugMode() { }

	public Deinterleaving GetDeinterleaving() { }

	public Mode GetMode() { }

	public NoiseType GetNoiseType() { }

	public Quality GetQuality() { }

	public RenderingPath GetRenderingPath() { }

	public Resolution GetResolution() { }

	public VarianceClipping GetTemporalFilterVarianceClipping() { }

	public override bool IsActive() { }

	public bool IsColorBleedingEnabled() { }

	public bool IsTemporalFilterEnabled() { }

	public override bool IsTileCompatible() { }

	public void SetAoBias(float bias) { }

	public void SetAoColor(Color baseColor) { }

	public void SetAoDistanceFalloff(float distanceFalloff) { }

	public void SetAoIntensity(float intensity) { }

	public void SetAoMaxDistance(float maxDistance) { }

	public void SetAoMaxRadiusPixels(float maxRadiusPixels) { }

	public void SetAoMultiBounceInfluence(float multiBounceInfluence) { }

	public void SetAoOffscreenSamplesContribution(float offscreenSamplesContribution) { }

	public void SetAoPerPixelNormals(PerPixelNormals perPixelNormals) { }

	public void SetAoRadius(float radius) { }

	public void SetBlurSharpness(float sharpness) { }

	public void SetBlurType(BlurType blurType) { }

	public void SetColorBleedingBrightnessMask(float brightnessMask) { }

	public void SetColorBleedingBrightnessMaskRange(Vector2 brightnessMaskRange) { }

	public void SetColorBleedingSaturation(float saturation) { }

	public void SetDebugMode(DebugMode debugMode) { }

	public void SetDeinterleaving(Deinterleaving deinterleaving) { }

	public void SetMode(Mode mode) { }

	public void SetNoiseType(NoiseType noiseType) { }

	public void SetQuality(Quality quality) { }

	public void SetRenderingPath(RenderingPath renderingPath) { }

	public void SetResolution(Resolution resolution) { }

	public void SetTemporalFilterVarianceClipping(VarianceClipping varianceClipping) { }

	public bool UseMultiBounce() { }

}

