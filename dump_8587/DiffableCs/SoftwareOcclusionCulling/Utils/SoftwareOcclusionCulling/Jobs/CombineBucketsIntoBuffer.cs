namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct CombineBucketsIntoBuffer : IJob
{
	[ReadOnly]
	public int OcclusionBufferWidth; //Field offset: 0x0
	[ReadOnly]
	public int OcclusionBufferBucketWidth; //Field offset: 0x4
	[ReadOnly]
	public int OcclusionBufferBucketHeight; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket0; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket1; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket2; //Field offset: 0x30
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket3; //Field offset: 0x40
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket4; //Field offset: 0x50
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket5; //Field offset: 0x60
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket6; //Field offset: 0x70
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket7; //Field offset: 0x80
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket8; //Field offset: 0x90
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket9; //Field offset: 0xA0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket10; //Field offset: 0xB0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket11; //Field offset: 0xC0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket12; //Field offset: 0xD0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket13; //Field offset: 0xE0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket14; //Field offset: 0xF0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket15; //Field offset: 0x100
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket16; //Field offset: 0x110
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket17; //Field offset: 0x120
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket18; //Field offset: 0x130
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket19; //Field offset: 0x140
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket20; //Field offset: 0x150
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket21; //Field offset: 0x160
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket22; //Field offset: 0x170
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket23; //Field offset: 0x180
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket24; //Field offset: 0x190
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket25; //Field offset: 0x1A0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket26; //Field offset: 0x1B0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket27; //Field offset: 0x1C0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket28; //Field offset: 0x1D0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket29; //Field offset: 0x1E0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket30; //Field offset: 0x1F0
	[ReadOnly]
	public NativeArray<Single> OcclusionBufferBucket31; //Field offset: 0x200
	[WriteOnly]
	public NativeArray<Single> OcclusionBuffer; //Field offset: 0x210

	private void CopyBucket(in NativeArray<Single>& occlusionBufferBucket, Byte* destination, int bucketOffsetX, int bucketOffsetY) { }

	public override void Execute() { }

}

