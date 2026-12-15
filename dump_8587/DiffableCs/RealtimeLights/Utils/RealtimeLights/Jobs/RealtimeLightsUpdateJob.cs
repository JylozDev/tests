namespace Utils.RealtimeLights.Jobs;

[BurstCompile]
public struct RealtimeLightsUpdateJob : IJobParallelForTransform
{
	[ReadOnly]
	public bool AdditionalLightsEnabled; //Field offset: 0x0
	[ReadOnly]
	public float3 CameraPosition; //Field offset: 0x4
	[ReadOnly]
	public NativeList<RealtimeLightData> RealtimeLightDatas; //Field offset: 0x10
	[WriteOnly]
	public ParallelWriter<RealtimeLightChange> LightChanges; //Field offset: 0x18

	public override void Execute(int index, TransformAccess transform) { }

	private static bool ShadowsEnabled(LightShadows lightShadows) { }

}

