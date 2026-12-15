namespace Utils.RenderersCullingSystem.Jobs;

[BurstCompile]
public struct CullObjectsBySizeAtDistance : IJobParallelFor
{
	[ReadOnly]
	public float2 CameraPositionXZ; //Field offset: 0x0
	[ReadOnly]
	public float2 CullDistanceStartEnd; //Field offset: 0x8
	[ReadOnly]
	public float2 CullSizeMinMax; //Field offset: 0x10
	[ReadOnly]
	public NativeArray<Single> RenderersSize; //Field offset: 0x18
	[ReadOnly]
	public NativeArray<float2> RenderersPositionXZ; //Field offset: 0x28
	public NativeArray<Boolean> RenderersCulled; //Field offset: 0x38
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToEnable; //Field offset: 0x48
	[WriteOnly]
	public ParallelWriter<Int32> RenderersToDisable; //Field offset: 0x50

	public override void Execute(int index) { }

	private static float InverseLerp(float a, float b, float value) { }

}

