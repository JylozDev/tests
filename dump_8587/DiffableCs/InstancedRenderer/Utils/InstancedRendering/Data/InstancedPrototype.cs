namespace Utils.InstancedRendering.Data;

public class InstancedPrototype
{
	public readonly List<InstancedPrototypeLodSettings> LodsSettings; //Field offset: 0x10
	public readonly List<InstancedPrototypeLod> Lods; //Field offset: 0x18
	public readonly float2 VisibleDistance; //Field offset: 0x20
	public readonly float LodSwitchOffsetHalfDistance; //Field offset: 0x28
	public readonly Bounds Bounds; //Field offset: 0x2C
	public readonly float4 BoundsRectMinMax; //Field offset: 0x44
	public readonly int2[] DistanceToMaxInstancesVisibleInRuntime; //Field offset: 0x58

	public InstancedPrototype(List<InstancedPrototypeLodSettings> lodsSettings, List<InstancedPrototypeLod> lods, float2 visibleDistance, float lodSwitchOffsetHalfDistance, Bounds bounds, int2[] distanceToMaxInstancesVisibleInRuntime) { }

}

