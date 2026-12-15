namespace WorldAO;

public static class WorldAOShaderConstants
{
	public static readonly int WorldAOTopDownDepth; //Field offset: 0x0
	public const int DilationPass = 5; //Field offset: 0x0
	public const int FilterOccludersHeightPass = 4; //Field offset: 0x0
	public const int DebugPass = 3; //Field offset: 0x0
	public const int VerticalBlurPass = 2; //Field offset: 0x0
	public const int HorizontalBlurPass = 1; //Field offset: 0x0
	public const int CombineAOPass = 0; //Field offset: 0x0
	public static readonly int WorldAOParams; //Field offset: 0x4
	public static readonly int WorldAOParams2; //Field offset: 0x8
	public static readonly int WorldAODepthCameraParams; //Field offset: 0xC
	public static readonly int WorldAODepthCameraParams2; //Field offset: 0x10
	public static readonly int DilationParams; //Field offset: 0x14
	public static readonly int SourceSize; //Field offset: 0x18
	public static readonly int SSAOParams; //Field offset: 0x1C
	public static readonly int WorldAOTwoSidesBlendEnabled; //Field offset: 0x20
	public static readonly int WorldAOTwoSidesPlanePosition; //Field offset: 0x24
	public static readonly int WorldAOTwoSidesPlaneNormal; //Field offset: 0x28
	public static readonly int WorldAOTwoSidesIntensity; //Field offset: 0x2C

	private static WorldAOShaderConstants() { }

}

