namespace Models.Physics.Utils.Terrain;

public class TerrainOverlapsQueryResult
{
	public int TrianglesCount; //Field offset: 0x10
	public TerrainOverlapsQueryTriangle[] Triangles; //Field offset: 0x18

	public TerrainOverlapsQueryResult(int capacity = 8) { }

}

