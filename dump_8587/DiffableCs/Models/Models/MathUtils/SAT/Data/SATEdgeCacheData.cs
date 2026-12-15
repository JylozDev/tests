namespace Models.MathUtils.SAT.Data;

public struct SATEdgeCacheData
{
	public int EdgeIndex; //Field offset: 0x0
	public float3 EdgeVertex1; //Field offset: 0x4
	public float3 EdgeVector; //Field offset: 0x10
	public float3 EdgeFace1Normal; //Field offset: 0x1C
	public float3 EdgeFace2Normal; //Field offset: 0x28

}

