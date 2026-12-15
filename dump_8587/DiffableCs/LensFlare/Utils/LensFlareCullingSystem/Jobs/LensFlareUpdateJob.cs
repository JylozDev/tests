namespace Utils.LensFlareCullingSystem.Jobs;

[BurstCompile]
public struct LensFlareUpdateJob : IJobParallelForTransform
{
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x0
	[ReadOnly]
	public NativeList<LensFlareData> LensFlareDatas; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<LensFlareChange> LensFlareChanges; //Field offset: 0x18

	public override void Execute(int index, TransformAccess transform) { }

}

