namespace UnityEngine.Rendering.RadeonRays;

internal class Scan
{
	private const uint kKeysPerThread = 4; //Field offset: 0x0
	private const uint kGroupSize = 256; //Field offset: 0x0
	private const uint kKeysPerGroup = 1024; //Field offset: 0x0
	private readonly ComputeShader shaderScan; //Field offset: 0x10
	private readonly int kernelScan; //Field offset: 0x18
	private readonly ComputeShader shaderReduce; //Field offset: 0x20
	private readonly int kernelReduce; //Field offset: 0x28

	public Scan(RadeonRaysShaders shaders) { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer buffer, uint inputKeysOffset, uint outputKeysOffset, uint scratchDataOffset, uint size) { }

	public static ulong GetScratchDataSizeInDwords(uint size) { }

	private void SetState(CommandBuffer cmd, ComputeShader shader, int kernelIndex, uint size, GraphicsBuffer buffer, uint inputKeysOffset, uint scratchDataOffset, uint outputKeysOffset) { }

}

