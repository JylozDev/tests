namespace Models.Models.WorldWaterZonesModel;

public class WorldWaterZonesModel : IWorldWaterZonesModel
{
	private struct WaterZoneLocalData
	{
		public int TreeId; //Field offset: 0x0
		public PhysicsBodyId BodyId; //Field offset: 0x4
		public Vector3 ShapePosition; //Field offset: 0xC
		public Quaternion ShapeOrientation; //Field offset: 0x18
		public ShapeType ShapeType; //Field offset: 0x28
		public int ShapeId; //Field offset: 0x2C
		public WaterZoneModel WaterZone; //Field offset: 0x30
		public OBB OBB; //Field offset: 0x38

	}

	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly BVHTree _tree; //Field offset: 0x18
	private readonly BVHTreeData _treeData; //Field offset: 0x20
	private readonly PhysicsLinkedListData<WaterZoneLocalData> _waterZones; //Field offset: 0x28
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyIdToLocalId; //Field offset: 0x30
	private readonly List<Int32> _queryResult; //Field offset: 0x38
	private readonly ManifoldSettings _manifoldSettings; //Field offset: 0x40

	public override int Count
	{
		 get { } //Length: 35
	}

	public WorldWaterZonesModel(PhysicsSceneModel physicsSceneModel, int capacity = 32) { }

	public override void Add(WaterZoneModel waterZone) { }

	public override void Clear() { }

	public override int get_Count() { }

	public override bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result) { }

	private override void Models.Models.WorldWaterZonesModel.IWorldWaterZonesModel.OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result) { }

	public void OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result) { }

	public override void Remove(WaterZoneModel waterZone) { }

	public override bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb) { }

}

