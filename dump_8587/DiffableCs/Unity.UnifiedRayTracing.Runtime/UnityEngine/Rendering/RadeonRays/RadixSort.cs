namespace UnityEngine.Rendering.RadeonRays;

internal class RadixSort
{
	private const uint kKeysPerThread = 4; //Field offset: 0x0
	private const uint kGroupSize = 256; //Field offset: 0x0
	private const uint kKeysPerGroup = 1024; //Field offset: 0x0
	private const int kNumBitsPerPass = 4; //Field offset: 0x0
	private readonly ComputeShader shaderBitHistogram; //Field offset: 0x10
	private readonly int kernelBitHistogram; //Field offset: 0x18
	private readonly ComputeShader shaderScatter; //Field offset: 0x20
	private readonly int kernelScatter; //Field offset: 0x28
	private readonly Scan scan; //Field offset: 0x30

	public RadixSort(RadeonRaysShaders shaders) { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer buffer, uint inputKeysOffset, uint outputKeysOffset, uint inputValuesOffset, uint outputValuesOffset, uint scratchDataOffset, uint size) { }

	public static ulong GetScratchDataSizeInDwords(uint size) { }

}

