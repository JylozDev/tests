namespace Models.Physics.RegularGrid;

public interface IPhysicsRegularGrid
{

	public PhysicsRegularGridData Build(float startX, float startY, float startZ, float sizeX, float sizeY, float sizeZ, float nodeSize, int itemsStartCapacity = 32, int linksStartCapacity = 32) { }

	public int Insert(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0) { }

	public void OverlapsQuery(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<Int32> result) { }

	public void RaycastQuery(PhysicsRegularGridData data, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<Int32> result) { }

	public void Remove(PhysicsRegularGridData data, int id) { }

	public void Warp(PhysicsRegularGridData data, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

}

