namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem.Jobs;

[BurstCompile]
public struct ReflectionProbesUpdateJob : IJobParallelForTransform
{
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x0
	[ReadOnly]
	public NativeList<ReflectionProbesData> ReflectionProbesDatas; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<ReflectionProbeChange> ReflectionProbesChanges; //Field offset: 0x18

	public override void Execute(int index, TransformAccess transform) { }

}

