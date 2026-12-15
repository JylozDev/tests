namespace Utils.InstancedRendering.SharedJobs;

[BurstCompile]
public struct ClearCountsJob : IJobParallelFor
{
	[WriteOnly]
	public NativeArray<Int32> Values; //Field offset: 0x0

	public override void Execute(int index) { }

}

