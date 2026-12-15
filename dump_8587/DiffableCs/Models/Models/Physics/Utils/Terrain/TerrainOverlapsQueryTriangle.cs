namespace Models.Physics.Utils.Terrain;

public struct TerrainOverlapsQueryTriangle
{
	public int TriangleIndex; //Field offset: 0x0
	public float3 LocalA; //Field offset: 0x4
	public float3 LocalB; //Field offset: 0x10
	public float3 LocalC; //Field offset: 0x1C
	public int IndexA; //Field offset: 0x28
	public int IndexB; //Field offset: 0x2C
	public int IndexC; //Field offset: 0x30

}

