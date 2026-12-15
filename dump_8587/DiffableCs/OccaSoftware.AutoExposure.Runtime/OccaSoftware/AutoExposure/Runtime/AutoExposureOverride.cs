namespace OccaSoftware.AutoExposure.Runtime;

[VolumeComponentMenu("Post-processing/Auto Exposure")]
public sealed class AutoExposureOverride : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Set to On to enable auto exposure processing. This effect automatically overrides the Color Adjustments \"Post Exposure\" Setting.")]
	public AutoExposureModeParameter mode; //Field offset: 0x38
	[Tooltip("You can clamp the lower bound of exposure values. Clamping the lower bound to a high value such as 1 will cause darker scenes to be overexposed. Refer to documentation for more detail on understanding EV values.")]
	public FloatParameter evMin; //Field offset: 0x40
	[Tooltip("You can clamp the upper bound of exposure values. Clamping the upper bound to a low value such as 5 will cause brighter scenes to be underexposed. Refer to documentation for more detail on understanding EV values.")]
	public FloatParameter evMax; //Field offset: 0x48
	[Tooltip("You can use the Exposure Compensation setting to adjust the baseline exposure for your shots. Exposure Compensation follows a power curve. -2 is one-fourth as bright, -1 is one-half as bright, 0 is default, +1 is twice as bright, +2 is four times as bright, and so on.")]
	public FloatParameter evCompensation; //Field offset: 0x50
	[Tooltip("You can configure an additional Exposure Compensation Curve that is applied on top of the fixed Exposure Compensation setting. Your curve should at least include the range of the EV Min to EV Max values. Exposure Compensation follows a power curve. -2 is one-fourth as bright, -1 is one-half as bright, 0 is default, +1 is twice as bright, +2 is four times as bright, and so on.")]
	public TextureCurveParameter compensationCurveParameter; //Field offset: 0x58
	[InspectorName("Mode")]
	[Tooltip("The mode that will be used to adjust exposure over time. Progressive animates the exposure over time. Instant jumps the exposure to the target value instantly.")]
	public AutoExposureAdapationModeParameter adaptationMode; //Field offset: 0x60
	[Tooltip("The rate (in f-stops) at which the Auto Exposure will adjust from dark to light scenes. Eyes are faster to adapt when moving from a dark to a light environment, so this value should generally be larger than the Light to Dark Speed.")]
	public FloatParameter darkToLightSpeed; //Field offset: 0x68
	[Tooltip("The rate (in f-stops) at which the Auto Exposure will adjust from light to dark scenes. Eyes are slower to adapt when moving from a light to a dark environment, so this value should generally be smaller than the Dark to Light Speed.")]
	public FloatParameter lightToDarkSpeed; //Field offset: 0x70
	[Tooltip("Set whether the metering mask should be sampled from a procedural radial falloff or a texture mask (to be provided by user). Textural mode with no texture results in no metering mask being applied.")]
	public AutoExposureMeteringMaskModeParameter meteringMaskMode; //Field offset: 0x78
	[Tooltip("A texture mask used to weight the relative importance of samples taken from various positions on screen. Automatically stretched to fit. Greyscale texture is expected and only the red channel is sampled.")]
	public TextureParameter meteringMaskTexture; //Field offset: 0x80
	[Tooltip("Controls the radial importance falloff for procedural metering masks. A higher value means that the importance decreases more rapidly as you approach the screen edges.")]
	public MinFloatParameter meteringProceduralFalloff; //Field offset: 0x88
	[Tooltip("Set the method used to calculate and apply the auto exposure. Compute is faster and more accurate, but only works on Compute-capable systems (SM4.5+).")]
	public AutoExposureRenderingModeParameter renderingMode; //Field offset: 0x90
	[Tooltip("Controls the number of samples taken to estimate the screen brightness. Higher sample counts increase the performance cost.")]
	public IntParameter sampleCount; //Field offset: 0x98
	[Tooltip("Set to On to randomize the sample positions each frame. Creates jitter when enabled. Set to Off to use fixed sample positions. Creates sudden jumps in exposure when disabled.")]
	public AutoExposureModeParameter animateSamplePositions; //Field offset: 0xA0
	[Tooltip("Sets the temporal filtering applied to the screen brightness estimate. A higher value means that more recent samples are weighted more strongly.")]
	public ClampedFloatParameter response; //Field offset: 0xA8
	[Tooltip("Set to On to enable sample clamping. Sample clamping reduces the variance of results in high-variance screen conditions at the cost of lower responsiveness and less accurate results.")]
	public AutoExposureModeParameter clampingEnabled; //Field offset: 0xB0
	[Tooltip("Controls the size of the clamping bracket in luminance units. A value of 1 corresponds to a bracket equal to the trailing luminance +/- 1.")]
	public FloatParameter clampingBracket; //Field offset: 0xB8

	public AutoExposureOverride() { }

	public override bool IsActive() { }

	public override bool IsTileCompatible() { }

}

