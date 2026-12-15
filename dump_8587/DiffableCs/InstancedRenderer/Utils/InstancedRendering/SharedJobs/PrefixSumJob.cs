namespace Utils.InstancedRendering.SharedJobs;

[BurstCompile]
public struct PrefixSumJob : IJob
{
	[ReadOnly]
	public NativeArray<Int32> Counts; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Bounds> PartitionBounds; //Field offset: 0x10
	[ReadOnly]
	public int PartitionCount; //Field offset: 0x20
	[ReadOnly]
	public int LODCount; //Field offset: 0x24
	[WriteOnly]
	public NativeArray<Int32> WriteOffsets; //Field offset: 0x28
	[WriteOnly]
	public NativeArray<Int32> LODStarts; //Field offset: 0x38
	[WriteOnly]
	public NativeArray<Int32> LODCounts; //Field offset: 0x48
	[WriteOnly]
	public NativeArray<Bounds> LODBounds; //Field offset: 0x58

	public override void Execute() { }

}

