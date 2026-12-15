namespace Models.Physics.RegularGrid;

public class PhysicsRegularGrid : IPhysicsRegularGrid
{
	private const int NullPtr = -1; //Field offset: 0x0

	public PhysicsRegularGrid() { }

	private void AddItemToNodes(PhysicsRegularGridData data, ref PhysicsRegularGridItemData item, int itemId) { }

	public override PhysicsRegularGridData Build(float startX, float startY, float startZ, float sizeX, float sizeY, float sizeZ, float nodeSize, int itemsStartCapacity = 32, int linksStartCapacity = 32) { }

	private ValueTuple<Int32, Single> CalculateGridCoordByPositionForRaycastQuery(float position, float startPosition, int dimensionNodesCount, float nodeSize, float invNodeSize) { }

	private void CutRayToRegularGridSpace(ref PhysicsRegularGridRaycastData data, float regularGridPositionX, float regularGridPositionY, float regularGridPositionZ, float regularGridSizeX, float regularGridSizeY, float regularGridSizeZ) { }

	public override int Insert(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, int userData = 0) { }

	public override void OverlapsQuery(PhysicsRegularGridData data, float minX, float minY, float minZ, float maxX, float maxY, float maxZ, List<Int32> result) { }

	private bool RaycastAABB(ref PhysicsRegularGridRaycastData data) { }

	public override void RaycastQuery(PhysicsRegularGridData data, float rayFromX, float rayFromY, float rayFromZ, float rayDirectionX, float rayDirectionY, float rayDirectionZ, float rayLength, List<Int32> result) { }

	public override void Remove(PhysicsRegularGridData data, int id) { }

	private void RemoveItemFromNodes(PhysicsRegularGridData data, ref PhysicsRegularGridItemData item) { }

	public override void Warp(PhysicsRegularGridData data, int id, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

}

