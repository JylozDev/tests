namespace Game.Global.Tattoo.Effects;

internal static class TattooShaderId
{
	public static readonly int Activity; //Field offset: 0x0
	public const string AdvanceKernel = "Advance"; //Field offset: 0x0
	public const string BuildGridKernel = "BuildGrid"; //Field offset: 0x0
	public const string ClearKernel = "Clear"; //Field offset: 0x0
	public const string ClearAtlasKernel = "ClearAtlas"; //Field offset: 0x0
	public const string ClearBinsKernel = "ClearBins"; //Field offset: 0x0
	public const string ClearCursorKernel = "ClearCursor"; //Field offset: 0x0
	public const string ClearDepthKernel = "ClearDepth"; //Field offset: 0x0
	public const string ClearGridKernel = "ClearGrid"; //Field offset: 0x0
	public const string ClearStateKernel = "ClearState"; //Field offset: 0x0
	public const string ClearTrailKernel = "ClearTrail"; //Field offset: 0x0
	public const string EmitKernel = "Emit"; //Field offset: 0x0
	public const string PadKernel = "Pad"; //Field offset: 0x0
	public const string RasterAtlasKernel = "RasterAtlas"; //Field offset: 0x0
	public const string RasterDepthKernel = "RasterDepth"; //Field offset: 0x0
	public const string ResolveTrailKernel = "ResolveTrail"; //Field offset: 0x0
	public const string ScanBlocksKernel = "ScanBlocks"; //Field offset: 0x0
	public const string ScanWeightsKernel = "ScanWeights"; //Field offset: 0x0
	public const string SimulateKernel = "Simulate"; //Field offset: 0x0
	public const string SkinVerticesKernel = "SkinVertices"; //Field offset: 0x0
	public const string AddOffsetsKernel = "AddOffsets"; //Field offset: 0x0
	public const string SpawnWeightsKernel = "SpawnWeights"; //Field offset: 0x0
	public const string SpreadKernel = "Spread"; //Field offset: 0x0
	public static readonly int Areas; //Field offset: 0x4
	public static readonly int BaseUV; //Field offset: 0x8
	public static readonly int Bins; //Field offset: 0xC
	public static readonly int Blocks; //Field offset: 0x10
	public static readonly int Bones; //Field offset: 0x14
	public static readonly int CameraDirection; //Field offset: 0x18
	public static readonly int CameraPosition; //Field offset: 0x1C
	public static readonly int CandidateCount; //Field offset: 0x20
	public static readonly int Capacity; //Field offset: 0x24
	public static readonly int Cdf; //Field offset: 0x28
	public static readonly int Cursor; //Field offset: 0x2C
	public static readonly int DeltaTime; //Field offset: 0x30
	public static readonly int Depth; //Field offset: 0x34
	public static readonly int DepthResolution; //Field offset: 0x38
	public static readonly int DepthTolerance; //Field offset: 0x3C
	public static readonly int DissolveScale; //Field offset: 0x40
	public static readonly int Drag; //Field offset: 0x44
	public static readonly int DropCount; //Field offset: 0x48
	public static readonly int Drops; //Field offset: 0x4C
	public static readonly int DrySeconds; //Field offset: 0x50
	public static readonly int EdgeWidth; //Field offset: 0x54
	public static readonly int FadeSeconds; //Field offset: 0x58
	public static readonly int Far; //Field offset: 0x5C
	public static readonly int FreeSlots; //Field offset: 0x60
	public static readonly int GridMin; //Field offset: 0x64
	public static readonly int GridScale; //Field offset: 0x68
	public static readonly int GridSize; //Field offset: 0x6C
	public static readonly int HashBuckets; //Field offset: 0x70
	public static readonly int Heads; //Field offset: 0x74
	public static readonly int IndexOffset; //Field offset: 0x78
	public static readonly int InfluenceRadii; //Field offset: 0x7C
	public static readonly int Lifetime; //Field offset: 0x80
	public static readonly int LifetimeVariance; //Field offset: 0x84
	public static readonly int Margin; //Field offset: 0x88
	public static readonly int MaskMap; //Field offset: 0x8C
	public static readonly int Near; //Field offset: 0x90
	public static readonly int Neighbors; //Field offset: 0x94
	public static readonly int Next; //Field offset: 0x98
	public static readonly int NormalOffset; //Field offset: 0x9C
	public static readonly int NormalToWorld; //Field offset: 0xA0
	public static readonly int NormalUV; //Field offset: 0xA4
	public static readonly int OffscreenGrace; //Field offset: 0xA8
	public static readonly int Orthographic; //Field offset: 0xAC
	public static readonly int OutwardSpeed; //Field offset: 0xB0
	public static readonly int Padded; //Field offset: 0xB4
	public static readonly int Particles; //Field offset: 0xB8
	public static readonly int Position; //Field offset: 0xBC
	public static readonly int PositionOffset; //Field offset: 0xC0
	public static readonly int Preference; //Field offset: 0xC4
	public static readonly int PreviousProgress; //Field offset: 0xC8
	public static readonly int Progress; //Field offset: 0xCC
	public static readonly int Projection; //Field offset: 0xD0
	public static readonly int Radius; //Field offset: 0xD4
	public static readonly int Redness; //Field offset: 0xD8
	public static readonly int RenderDrops; //Field offset: 0xDC
	public static readonly int Reset; //Field offset: 0xE0
	public static readonly int Resolution; //Field offset: 0xE4
	public static readonly int Rest; //Field offset: 0xE8
	public static readonly int RiseSeconds; //Field offset: 0xEC
	public static readonly int RiseSpeed; //Field offset: 0xF0
	public static readonly int Scale; //Field offset: 0xF4
	public static readonly int Seed; //Field offset: 0xF8
	public static readonly int Segment; //Field offset: 0xFC
	public static readonly int Size; //Field offset: 0x100
	public static readonly int SizeRandomness; //Field offset: 0x104
	public static readonly int SkinToWorld; //Field offset: 0x108
	public static readonly int Skinned; //Field offset: 0x10C
	public static readonly int Speed; //Field offset: 0x110
	public static readonly int SpeedRandomness; //Field offset: 0x114
	public static readonly int Spin; //Field offset: 0x118
	public static readonly int State; //Field offset: 0x11C
	public static readonly int Stride; //Field offset: 0x120
	public static readonly int SweatSurfaceBins; //Field offset: 0x124
	public static readonly int SweatSurfaceDrops; //Field offset: 0x128
	public static readonly int SweatSurfaceEnabled; //Field offset: 0x12C
	public static readonly int SweatSurfaceGridMin; //Field offset: 0x130
	public static readonly int SweatSurfaceGridScale; //Field offset: 0x134
	public static readonly int SweatSurfaceGridSize; //Field offset: 0x138
	public static readonly int SweatSurfaceInfluenceRadii; //Field offset: 0x13C
	public static readonly int SweatSurfaceTrail; //Field offset: 0x140
	public static readonly int SweatSurfaceTrailStrength; //Field offset: 0x144
	public static readonly int SweatSurfaceWords; //Field offset: 0x148
	public static readonly int TailLength; //Field offset: 0x14C
	public static readonly int TattooEdgeWidth; //Field offset: 0x150
	public static readonly int TattooRednessEnabled; //Field offset: 0x154
	public static readonly int TattooRednessMap; //Field offset: 0x158
	public static readonly int TattooRednessStrength; //Field offset: 0x15C
	public static readonly int TattooRednessTint; //Field offset: 0x160
	public static readonly int TattooTransitionMap; //Field offset: 0x164
	public static readonly int TimeValue; //Field offset: 0x168
	public static readonly int Trail; //Field offset: 0x16C
	public static readonly int TrailResolution; //Field offset: 0x170
	public static readonly int TrailStamp; //Field offset: 0x174
	public static readonly int TrailWidth; //Field offset: 0x178
	public static readonly int TriangleCount; //Field offset: 0x17C
	public static readonly int Triangles; //Field offset: 0x180
	public static readonly int Turbulence; //Field offset: 0x184
	public static readonly int UV; //Field offset: 0x188
	public static readonly int Variation; //Field offset: 0x18C
	public static readonly int VertexCount; //Field offset: 0x190
	public static readonly int Vertices; //Field offset: 0x194
	public static readonly int View; //Field offset: 0x198
	public static readonly int Wandering; //Field offset: 0x19C
	public static readonly int WeightOffset; //Field offset: 0x1A0
	public static readonly int WeightStride; //Field offset: 0x1A4
	public static readonly int Weights; //Field offset: 0x1A8
	public static readonly int WordCount; //Field offset: 0x1AC

	private static TattooShaderId() { }

	public static bool TryGetSupportedKernel(ComputeShader shader, string kernelName, out int kernel) { }

}

