namespace Game.Rendering.SDFEffects;

public static class SDFEffectShaderConstants
{
	public const string ClearEmitterGridKernel = "ClearEmitterGrid"; //Field offset: 0x0
	public const string BuildEmitterGridKernel = "BuildEmitterGrid"; //Field offset: 0x0
	public static readonly int EmitterSDFs; //Field offset: 0x0
	public static readonly int EmitterCellCounts; //Field offset: 0x4
	public static readonly int EmitterCellCountsRW; //Field offset: 0x8
	public static readonly int EmitterCellSdfIndices; //Field offset: 0xC
	public static readonly int EmitterCellSdfIndicesRW; //Field offset: 0x10
	public static readonly int EmitterGridOriginWS; //Field offset: 0x14
	public static readonly int EmitterSdfCount; //Field offset: 0x18
	public static readonly int EmitterCellSdfStride; //Field offset: 0x1C

	private static SDFEffectShaderConstants() { }

}

