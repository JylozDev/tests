namespace UnityEngine.Rendering.RadeonRays;

internal class HlbvhBuilder
{
	private struct ScratchBufferLayout
	{
		public uint PrimitiveRefs; //Field offset: 0x0
		public uint MortonCodes; //Field offset: 0x4
		public uint SortedPrimitiveRefs; //Field offset: 0x8
		public uint SortedMortonCodes; //Field offset: 0xC
		public uint SortMemory; //Field offset: 0x10
		public uint Aabb; //Field offset: 0x14
		public uint LeafParents; //Field offset: 0x18
		public uint InternalNodeRange; //Field offset: 0x1C
		public uint TotalSize; //Field offset: 0x20

		public static ScratchBufferLayout Create(uint triangleCount) { }

		private uint Reserve(uint size) { }

	}

	private const uint kTrianglesPerThread = 8; //Field offset: 0x0
	private const uint kGroupSize = 256; //Field offset: 0x0
	private const uint kTrianglesPerGroup = 2048; //Field offset: 0x0
	private readonly ComputeShader shaderBuildHlbvh; //Field offset: 0x10
	private readonly int kernelInit; //Field offset: 0x18
	private readonly int kernelCalculateAabb; //Field offset: 0x1C
	private readonly int kernelCalculateMortonCodes; //Field offset: 0x20
	private readonly int kernelBuildTreeBottomUp; //Field offset: 0x24
	private readonly RadixSort radixSort; //Field offset: 0x28

	public HlbvhBuilder(RadeonRaysShaders shaders) { }

	private void BindKernelArguments(CommandBuffer cmd, int kernel, GraphicsBuffer vertices, GraphicsBuffer indices, GraphicsBuffer scratch, ScratchBufferLayout scratchLayout, BottomLevelLevelAccelStruct result, bool setSortedCodes) { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer vertices, int verticesOffset, uint vertexStride, GraphicsBuffer indices, int indicesOffset, int baseIndex, IndexFormat indexFormat, uint triangleCount, GraphicsBuffer scratch, in BottomLevelLevelAccelStruct result) { }

	public static uint GetBvhNodeCount(uint leafCount) { }

	public uint GetResultDataSizeInDwords(uint triangleCount) { }

	public uint GetScratchDataSizeInDwords(uint triangleCount) { }

}

