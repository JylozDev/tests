namespace Utils.LightProbesManager.Jobs.CustomLightProbes;

[BurstCompile]
public struct CustomLightProbesFindValueForLightProbeReceivers : IJobParallelForTransform
{
	[ReadOnly]
	public float MinimalDistanceSqForUpdate; //Field offset: 0x0
	[ReadOnly]
	public LightAndOcclusionProbeData AmbientProbeData; //Field offset: 0x4
	[ReadOnly]
	public NativeList<LightProbeReceiverData> LightProbeReceiverDatas; //Field offset: 0x88
	[ReadOnly]
	public UnsafeList<CustomLightProbesDataRuntime> CustomLightProbesDataRuntimes; //Field offset: 0x90
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0xA8
	[ReadOnly]
	public bool MaterialSettingsDebugModeEnabled; //Field offset: 0xB8
	[WriteOnly]
	public ParallelWriter<Int32, LightProbeChange> LightProbeReceiverArrayIdToCustomLightProbeChange; //Field offset: 0xC0

	public override void Execute(int index, TransformAccess transform) { }

}

