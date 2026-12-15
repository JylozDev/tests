namespace Game.Rendering.GrassEffects;

public static class GrassEffectShaderConstants
{
	public const string UpdateGridKernel = "UpdateGrassEffectGrid"; //Field offset: 0x0
	public const string RasterizeSDFsKernel = "RasterizeGrassEffectSDFs"; //Field offset: 0x0
	public static readonly int Grid; //Field offset: 0x0
	public static readonly int PreviousGrid; //Field offset: 0x4
	public static readonly int ResultGrid; //Field offset: 0x8
	public static readonly int GridOriginWS; //Field offset: 0xC
	public static readonly int PreviousGridOriginWS; //Field offset: 0x10
	public static readonly int DeltaTime; //Field offset: 0x14
	public static readonly int HistoryValid; //Field offset: 0x18
	public static readonly GlobalKeyword GridEnabled; //Field offset: 0x1C
	public static readonly int EmitterBendStrength; //Field offset: 0x20

	private static GrassEffectShaderConstants() { }

}

