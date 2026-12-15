namespace Models.Physics.Utils.Terrain;

public class TerrainSpatialTreeQueryResult
{
	public int TrianglesCount; //Field offset: 0x10
	public TerrainSpatialTreeTriangle[] Triangles; //Field offset: 0x18

	public TerrainSpatialTreeQueryResult(int capacity = 8) { }

}

