namespace Models.Physics.Utils.Terrain.SpatialTreeQuery;

public class TerrainSpatialTreeOverlapsQuery : ITerrainSpatialTreeQuery
{
	public Vector3 OverlapsMin; //Field offset: 0x10
	public Vector3 OverlapsMax; //Field offset: 0x1C

	public TerrainSpatialTreeOverlapsQuery() { }

	public override bool Make(float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

}

