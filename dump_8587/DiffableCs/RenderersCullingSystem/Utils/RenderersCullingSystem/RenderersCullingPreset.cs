namespace Utils.RenderersCullingSystem;

public class RenderersCullingPreset
{
	public RenderersCullingMode Mode; //Field offset: 0x10
	public Vector2 CullDistanceStartEnd; //Field offset: 0x14
	public Vector2 CullSizeMinMax; //Field offset: 0x1C
	[Range(0, 1)]
	public float CullScreenSize; //Field offset: 0x24
	public float CullScreenSizeMinDistanceOnGround; //Field offset: 0x28
	public float CullScreenSizeMinDistanceInAir; //Field offset: 0x2C

	public RenderersCullingPreset() { }

}

