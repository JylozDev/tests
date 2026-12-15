namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct ClearOcclusionCollectionsPerFrameData : IJob
{
	[ReadOnly]
	public float FarClipPlane; //Field offset: 0x0
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket0; //Field offset: 0x8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket1; //Field offset: 0x18
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket2; //Field offset: 0x28
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket3; //Field offset: 0x38
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket4; //Field offset: 0x48
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket5; //Field offset: 0x58
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket6; //Field offset: 0x68
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket7; //Field offset: 0x78
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket8; //Field offset: 0x88
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket9; //Field offset: 0x98
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket10; //Field offset: 0xA8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket11; //Field offset: 0xB8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket12; //Field offset: 0xC8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket13; //Field offset: 0xD8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket14; //Field offset: 0xE8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket15; //Field offset: 0xF8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket16; //Field offset: 0x108
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket17; //Field offset: 0x118
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket18; //Field offset: 0x128
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket19; //Field offset: 0x138
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket20; //Field offset: 0x148
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket21; //Field offset: 0x158
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket22; //Field offset: 0x168
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket23; //Field offset: 0x178
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket24; //Field offset: 0x188
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket25; //Field offset: 0x198
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket26; //Field offset: 0x1A8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket27; //Field offset: 0x1B8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket28; //Field offset: 0x1C8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket29; //Field offset: 0x1D8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket30; //Field offset: 0x1E8
	[WriteOnly]
	public NativeArray<Single> OcclusionBufferBucket31; //Field offset: 0x1F8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket0; //Field offset: 0x208
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket1; //Field offset: 0x218
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket2; //Field offset: 0x228
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket3; //Field offset: 0x238
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket4; //Field offset: 0x248
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket5; //Field offset: 0x258
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket6; //Field offset: 0x268
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket7; //Field offset: 0x278
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket8; //Field offset: 0x288
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket9; //Field offset: 0x298
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket10; //Field offset: 0x2A8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket11; //Field offset: 0x2B8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket12; //Field offset: 0x2C8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket13; //Field offset: 0x2D8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket14; //Field offset: 0x2E8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket15; //Field offset: 0x2F8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket16; //Field offset: 0x308
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket17; //Field offset: 0x318
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket18; //Field offset: 0x328
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket19; //Field offset: 0x338
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket20; //Field offset: 0x348
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket21; //Field offset: 0x358
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket22; //Field offset: 0x368
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket23; //Field offset: 0x378
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket24; //Field offset: 0x388
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket25; //Field offset: 0x398
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket26; //Field offset: 0x3A8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket27; //Field offset: 0x3B8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket28; //Field offset: 0x3C8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket29; //Field offset: 0x3D8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket30; //Field offset: 0x3E8
	[WriteOnly]
	public NativeArray<Int32> OcclusionBufferMaskBucket31; //Field offset: 0x3F8

	public override void Execute() { }

}

