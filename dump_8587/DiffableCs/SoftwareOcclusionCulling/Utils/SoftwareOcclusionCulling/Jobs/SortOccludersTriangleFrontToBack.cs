namespace Utils.SoftwareOcclusionCulling.Jobs;

[BurstCompile]
public struct SortOccludersTriangleFrontToBack : IJob
{
	public NativeList<OccluderTriangleRasterizationData> OccludersTriangleRasterizationDatasBucket; //Field offset: 0x0

	public override void Execute() { }

}

