namespace Utils.InstancedRendering.SharedJobs;

[BurstCompile]
public struct SortFrontToBackJob : IJobParallelFor
{
	[NativeDisableParallelForRestriction]
	public NativeArray<Instance> Instances; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<Int32> LODStarts; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<Int32> LODCounts; //Field offset: 0x20
	[ReadOnly]
	public bool WriteDrawData; //Field offset: 0x30
	[NativeDisableParallelForRestriction]
	public NativeArray<InstanceDrawData> DrawData; //Field offset: 0x38

	public override void Execute(int lodIndex) { }

	private void WriteSortedDrawData(int lodStart, int instancesInLodCount) { }

}

