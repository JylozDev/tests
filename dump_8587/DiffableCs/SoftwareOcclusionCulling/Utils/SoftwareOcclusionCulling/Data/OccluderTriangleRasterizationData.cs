namespace Utils.SoftwareOcclusionCulling.Data;

public struct OccluderTriangleRasterizationData : IComparable<OccluderTriangleRasterizationData>
{
	public const int SubpixelScale = 65536; //Field offset: 0x0
	public int2 PositionSubpixel0; //Field offset: 0x0
	public int2 PositionSubpixel1; //Field offset: 0x8
	public int2 PositionSubpixel2; //Field offset: 0x10
	public int MinX; //Field offset: 0x18
	public int MaxX; //Field offset: 0x1C
	public int MinY; //Field offset: 0x20
	public int MaxY; //Field offset: 0x24
	public float3 InverseDepthWeights; //Field offset: 0x28
	public float2 InverseDepthSteps; //Field offset: 0x34
	public float SortDepth; //Field offset: 0x3C

	public override int CompareTo(OccluderTriangleRasterizationData other) { }

	private static long EvaluateEdge(int2 start, int2 end, int2 sample) { }

	private static float EvaluateInverseDepth(long edge01, long edge12, long edge20, float3 inverseDepthWeights) { }

	private static long GetEdgeStepX(int2 start, int2 end) { }

	private static long GetEdgeStepY(int2 start, int2 end) { }

	public static bool TryCreate(float2 positionVpsPixels0, float2 positionVpsPixels1, float2 positionVpsPixels2, int minX, int maxX, int minY, int maxY, float3 depths, out OccluderTriangleRasterizationData data) { }

}

