namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct RasterizeOccludersToOcclusionBufferBucket : IJob
{
	[IsReadOnly]
	private struct EdgeSteps
	{
		public readonly long X; //Field offset: 0x0
		public readonly long Y; //Field offset: 0x8
		public readonly long MinimumCoverageOffset; //Field offset: 0x10
		public readonly long MaximumCoverageOffset; //Field offset: 0x18
		public readonly bool IsTopLeft; //Field offset: 0x20

		public EdgeSteps(int2 start, int2 end) { }

	}

	private const float _fullyCoveredInverseDepthBias = 0,999999; //Field offset: 0x0
	[ReadOnly]
	public float FarClipPlane; //Field offset: 0x0
	[ReadOnly]
	public int OcclusionBufferBucketOffsetY; //Field offset: 0x4
	[ReadOnly]
	public int OcclusionBufferBucketWidth; //Field offset: 0x8
	[ReadOnly]
	public NativeList<OccluderTriangleRasterizationData> OccludersTriangleRasterizationDatasBucket; //Field offset: 0x10
	public NativeArray<Single> OcclusionBufferBucket; //Field offset: 0x18
	public NativeArray<Int32> OcclusionBufferMaskBucket; //Field offset: 0x28

	private static long EvaluateEdge(int2 start, int2 end, int2 sample) { }

	private static float EvaluateInverseDepth(long edge01, long edge12, long edge20, float3 inverseDepthWeights) { }

	public override void Execute() { }

	private void FinalizePixels() { }

	private static float GetMinimumInverseDepth(float inverseDepth, float inverseDepthStepX, float inverseDepthStepY) { }

	private static float GetMinimumMissingInverseDepth(int currentMask, float inverseDepth, float inverseDepthStepX, float inverseDepthStepY) { }

	private static bool IsAllBitsSet(int n) { }

	private static bool IsBitSet(ref int target, int id) { }

	private static bool IsInsideEdge(long value, bool isTopLeft) { }

	private static bool IsTopLeftEdge(int2 start, int2 end) { }

	private void ProcessTriangle(OccluderTriangleRasterizationData data) { }

	private static void SetBit(ref int target, int id) { }

}

