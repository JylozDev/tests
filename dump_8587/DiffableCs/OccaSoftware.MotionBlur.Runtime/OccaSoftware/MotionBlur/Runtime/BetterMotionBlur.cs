namespace OccaSoftware.MotionBlur.Runtime;

[VolumeComponentMenu("OccaSoftware/Better Motion Blur")]
public sealed class BetterMotionBlur : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Set to On to enable Motion Blur processing.")]
	public ModeParameter mode; //Field offset: 0x38
	[Tooltip("Quality level used by the motion blur. Higher quality levels give better results but require more processing power.")]
	public QualityLevelParameter qualityLevel; //Field offset: 0x40
	[Tooltip("Simulated shutter speed. Affects the intensity of the motion blur effect. [units: seconds per frame]. For reference values, see: https://en.wikipedia.org/wiki/Shutter_speed.")]
	public FloatParameter shutterSpeed; //Field offset: 0x48
	[Tooltip("Enables Depth Separation. Depth Separation will force objects in the background to ignore foreground objects during blurring. This improves quality but has a performance cost.")]
	public ModeParameter depthSeparationMode; //Field offset: 0x50
	[Tooltip("The world-space distance for the maximum depth limit.")]
	public FloatParameter depthSeparationDistance; //Field offset: 0x58
	[Tooltip("When enabled, motion blur will not be applied to meshes in the layer mask.")]
	public ModeParameter maskMode; //Field offset: 0x60
	[Tooltip("When enabled, motion blur to other objects will exclude masked objects. When disabled, motion blur to other objects may include masked objects.")]
	public BoolParameter preferStrictMasks; //Field offset: 0x68
	[Tooltip("When enabled, motion blur will invert the mask, which will cause the layer mask to specify the layers to include in motion blur rendering.")]
	public BoolParameter invertMask; //Field offset: 0x70
	[Tooltip("Used to specify the layers to exclude from motion blur rendering.")]
	public LayerMaskParameter layerMask; //Field offset: 0x78

	public BetterMotionBlur() { }

	public override bool IsActive() { }

	public override bool IsTileCompatible() { }

	private void OnValidate() { }

	public int QualityValue(QualityLevel qualityLevel) { }

}

