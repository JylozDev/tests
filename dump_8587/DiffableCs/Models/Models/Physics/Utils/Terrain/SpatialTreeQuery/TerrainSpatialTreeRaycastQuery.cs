namespace Models.Physics.Utils.Terrain.SpatialTreeQuery;

public class TerrainSpatialTreeRaycastQuery : ITerrainSpatialTreeQuery
{
	public Vector3 RayFrom; //Field offset: 0x10
	public Vector3 RayDirection; //Field offset: 0x1C
	public float RayLength; //Field offset: 0x28

	public TerrainSpatialTreeRaycastQuery() { }

	public override bool Make(float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

}

