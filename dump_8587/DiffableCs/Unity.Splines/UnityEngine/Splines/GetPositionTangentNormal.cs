namespace UnityEngine.Splines;

public struct GetPositionTangentNormal : IJobParallelFor
{
	[ReadOnly]
	public NativeSpline Spline; //Field offset: 0x0
	[WriteOnly]
	public NativeArray<float3> Positions; //Field offset: 0x48
	[WriteOnly]
	public NativeArray<float3> Tangents; //Field offset: 0x58
	[WriteOnly]
	public NativeArray<float3> Normals; //Field offset: 0x68

	public override void Execute(int index) { }

}

