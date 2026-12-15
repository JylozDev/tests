namespace Utils.InstancedRendering.Data;

public class InstancedRendererIndirectData : INativeDisposable, IDisposable
{
	[CompilerGenerated]
	private readonly NativeArray<float4> <PositionsAndScales>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly NativeArray<Single> <LodSwitchOffsetFactors>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly NativeArray<InstancedMeshProperties> <InstancesMeshProperties>k__BackingField; //Field offset: 0x30

	public NativeArray<InstancedMeshProperties> InstancesMeshProperties
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public NativeArray<Single> LodSwitchOffsetFactors
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public NativeArray<float4> PositionsAndScales
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public InstancedRendererIndirectData(InstancedPrototype instancedPrototype, InstancesPerPrototype instancesPerPrototype) { }

	public override void Dispose() { }

	public override JobHandle Dispose(JobHandle inputDeps) { }

	[CompilerGenerated]
	public NativeArray<InstancedMeshProperties> get_InstancesMeshProperties() { }

	[CompilerGenerated]
	public NativeArray<Single> get_LodSwitchOffsetFactors() { }

	[CompilerGenerated]
	public NativeArray<float4> get_PositionsAndScales() { }

}

