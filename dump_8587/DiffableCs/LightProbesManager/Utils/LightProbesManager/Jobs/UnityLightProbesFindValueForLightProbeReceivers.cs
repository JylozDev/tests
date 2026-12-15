namespace Utils.LightProbesManager.Jobs;

[BurstCompile]
public struct UnityLightProbesFindValueForLightProbeReceivers : IJobParallelForTransform
{
	[ReadOnly]
	public float MinimalDistanceSqForUpdate; //Field offset: 0x0
	[ReadOnly]
	public LightAndOcclusionProbeData AmbientProbeData; //Field offset: 0x4
	[ReadOnly]
	public NativeList<LightProbeReceiverData> LightProbeReceiverDatas; //Field offset: 0x88
	[ReadOnly]
	public NativeArray<OrientedBoundingBox> Rooms; //Field offset: 0x90
	[ReadOnly]
	public NativeArray<Plane> CameraPlanes; //Field offset: 0xA0
	[ReadOnly]
	public bool MaterialSettingsDebugModeEnabled; //Field offset: 0xB0
	[ReadOnly]
	public LightProbesQuery LightProbeQuery; //Field offset: 0xB8
	[WriteOnly]
	public ParallelWriter<LightProbeChange> LightProbeChanges; //Field offset: 0xC8

	public override void Execute(int index, TransformAccess transform) { }

}

