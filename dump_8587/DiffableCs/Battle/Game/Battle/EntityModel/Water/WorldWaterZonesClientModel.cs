namespace Game.Battle.EntityModel.Water;

public class WorldWaterZonesClientModel : IWorldWaterZonesModel
{
	private struct WaterZoneLocalData
	{
		public OrientedBoundingBox OrientedBoundingBox; //Field offset: 0x0
		public Matrix4x4 TransformMatrix; //Field offset: 0x3C
		public WaterZoneModel WaterZone; //Field offset: 0x80

	}

	private readonly IWorldWaterZonesModel _worldWaterZones; //Field offset: 0x10
	private readonly PhysicsLinkedListData<WaterZoneLocalData> _waterZones; //Field offset: 0x18
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyIdToLocalId; //Field offset: 0x20
	private readonly List<PhysicsBodyId> _queryBodyIdResult; //Field offset: 0x28

	public override int Count
	{
		 get { } //Length: 73
	}

	public WorldWaterZonesClientModel(PhysicsSceneModel physicsSceneModel, int capacity = 32) { }

	public override void Add(WaterZoneModel waterZone) { }

	public override void Clear() { }

	public override int get_Count() { }

	private void GetBoundariesWithinWaterZoneSpace(Bounds bounds, ref WaterZoneLocalData waterZoneLocalData, out Vector3 minA, out Vector3 maxA, out Vector3 minB, out Vector3 maxB) { }

	public int GetOrientedBoundingBoxes(bool excludeDecorative, Span<OrientedBoundingBox> result) { }

	public override bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result) { }

	private bool Intersects(in Bounds bounds, ref WaterZoneLocalData waterZoneLocalData, out float normalizedOverlapPositionY) { }

	private static bool Intersects(in Vector3 minA, in Vector3 maxA, in Vector3 minB, in Vector3 maxB) { }

	public bool IntersectsWithWaterRoughly(in Bounds bounds, bool excludeDecorative, out float normalizedOverlapPositionY) { }

	private override void Models.Models.WorldWaterZonesModel.IWorldWaterZonesModel.OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result) { }

	public void OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result) { }

	public override void Remove(WaterZoneModel waterZone) { }

	public override bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb) { }

}

