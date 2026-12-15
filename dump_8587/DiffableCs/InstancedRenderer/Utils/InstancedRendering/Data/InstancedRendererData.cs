namespace Utils.InstancedRendering.Data;

public struct InstancedRendererData : INativeDisposable, IDisposable
{
	private NativeList<float4> _positionsAndScales; //Field offset: 0x0
	private NativeList<Single> _lodSwitchOffsetFactors; //Field offset: 0x8
	private NativeList<Vector4> _colors; //Field offset: 0x10
	private NativeList<Matrix4x4> _transforms; //Field offset: 0x18

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 75
	}

	public InstancedRendererData(InstancesPerPrototype instancesPerPrototype, float lodSwitchOffsetHalfDistance) { }

	public InstancedRendererData(NativeList<float4> positionsAndScales, NativeList<Single> lodSwitchOffsetFactors, NativeList<Vector4> colors, NativeList<Matrix4x4> transforms) { }

	public override JobHandle Dispose(JobHandle inputDeps) { }

	public override void Dispose() { }

	[IsReadOnly]
	public int get_Count() { }

	public NativeArray<Vector4> GetColors() { }

	public ReadOnly<Single> GetLodSwitchOffsetFactors() { }

	public ReadOnly<float4> GetPositionsAndScales() { }

	public NativeArray<Matrix4x4> GetTransforms() { }

}

