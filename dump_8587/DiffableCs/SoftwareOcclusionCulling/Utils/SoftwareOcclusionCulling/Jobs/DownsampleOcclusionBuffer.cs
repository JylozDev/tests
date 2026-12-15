namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct DownsampleOcclusionBuffer : IJob
{
	[ReadOnly]
	public NativeArray<Single> OcclusionBuffer; //Field offset: 0x0
	[ReadOnly]
	public int OcclusionBufferWidth; //Field offset: 0x10
	[ReadOnly]
	public int OcclusionBufferHeight; //Field offset: 0x14
	[ReadOnly]
	public int OcclusionBufferDownsampledWidth; //Field offset: 0x18
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferDownsampled; //Field offset: 0x20

	public override void Execute() { }

	private int GetPixelId(int pixelIdX, int pixelIdY) { }

	private int GetPixelIdDownsampled(int pixelIdX, int pixelIdY) { }

}

