namespace WorldAO;

[VolumeComponentMenu("Kefir/WorldAO")]
public class WorldAOVolumeComponent : VolumeComponent, IPostProcessComponent
{
	[Header("First Gradient")]
	public ClampedFloatParameter Intensity; //Field offset: 0x38
	public ClampedFloatParameter Pow; //Field offset: 0x40
	public ClampedFloatParameter Offset; //Field offset: 0x48
	public ClampedFloatParameter SmoothLimitBlacks; //Field offset: 0x50
	[Header("Depth Camera Settings")]
	public ClampedFloatParameter MinWorldPositionY; //Field offset: 0x58
	public Vector3Parameter CameraPosition; //Field offset: 0x60
	public FloatParameter CameraOrthographicSize; //Field offset: 0x68
	public FloatParameter CameraOrthographicSizeForLodCalculation; //Field offset: 0x70
	public FloatParameter CameraFarClipPlane; //Field offset: 0x78
	[Header("Depth Texture Post Processing")]
	public ClampedFloatParameter LimitOccluderHeight; //Field offset: 0x80
	public ClampedIntParameter DilationPassesCount; //Field offset: 0x88
	public BoolParameter Downsampling; //Field offset: 0x90
	public ClampedIntParameter BlurPassesCount; //Field offset: 0x98
	[Header("Debug")]
	public BoolParameter Debug; //Field offset: 0xA0

	public WorldAOVolumeComponent() { }

	public override bool IsActive() { }

	public override bool IsTileCompatible() { }

}

