namespace UnityEngine.Rendering.RadeonRays;

internal sealed class RestructureBvh : IDisposable
{
	private struct ScratchBufferLayout
	{
		public uint LeafParents; //Field offset: 0x0
		public uint TreeletCount; //Field offset: 0x4
		public uint TreeletRoots; //Field offset: 0x8
		public uint PrimitiveCounts; //Field offset: 0xC
		public uint TotalSize; //Field offset: 0x10

		public static ScratchBufferLayout Create(uint triangleCount) { }

		private uint Reserve(uint size) { }

	}

	private const int numIterations = 3; //Field offset: 0x0
	private const uint kGroupSize = 256; //Field offset: 0x0
	private const uint kTrianglesPerThread = 8; //Field offset: 0x0
	private const uint kTrianglesPerGroup = 2048; //Field offset: 0x0
	private const uint kMinPrimitivesPerTreelet = 64; //Field offset: 0x0
	private const int kMaxThreadGroupsPerDispatch = 65535; //Field offset: 0x0
	private readonly ComputeShader shader; //Field offset: 0x10
	private readonly int kernelInitPrimitiveCounts; //Field offset: 0x18
	private readonly int kernelFindTreeletRoots; //Field offset: 0x1C
	private readonly int kernelRestructure; //Field offset: 0x20
	private readonly int kernelPrepareTreeletsDispatchSize; //Field offset: 0x24
	private readonly GraphicsBuffer treeletDispatchIndirectBuffer; //Field offset: 0x28

	public RestructureBvh(RadeonRaysShaders shaders) { }

	private void BindKernelArguments(CommandBuffer cmd, int kernel, GraphicsBuffer vertices, GraphicsBuffer scratch, BottomLevelLevelAccelStruct result) { }

	public override void Dispose() { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer vertices, int verticesOffset, uint vertexStride, uint triangleCount, GraphicsBuffer scratch, in BottomLevelLevelAccelStruct result) { }

	public static uint GetBvhNodeCount(uint leafCount) { }

	public ulong GetScratchDataSizeInDwords(uint triangleCount) { }

}

