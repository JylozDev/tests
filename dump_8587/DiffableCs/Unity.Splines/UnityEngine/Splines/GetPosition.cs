namespace UnityEngine.Splines;

[BurstCompile]
public struct GetPosition : IJobParallelFor
{
	[ReadOnly]
	public NativeSpline Spline; //Field offset: 0x0
	[WriteOnly]
	public NativeArray<float3> Positions; //Field offset: 0x48

	public override void Execute(int index) { }

}

