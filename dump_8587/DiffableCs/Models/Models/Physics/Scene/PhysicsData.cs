namespace Models.Physics.Scene;

public class PhysicsData
{
	public PhysicsBodyIdType BakedStaticBodyIdType; //Field offset: 0x10
	public BVHTreeData BakedStaticTree; //Field offset: 0x18
	public PhysicsStaticShapesData BakedStaticShapes; //Field offset: 0x20
	public PhysicsLinkedListData<StaticBodyData> BakedStaticBodies; //Field offset: 0x28
	public PhysicsBodyIdType RuntimeStaticBodyIdType; //Field offset: 0x30
	public BVHTreeData RuntimeStaticTree; //Field offset: 0x38
	public PhysicsShapesData RuntimeStaticShapes; //Field offset: 0x40
	public PhysicsLinkedListData<RigidBodyData> RuntimeStaticBodies; //Field offset: 0x48
	public PhysicsBodyIdType RuntimeDynamicBodyIdType; //Field offset: 0x50
	public PhysicsRegularGridData RuntimeDynamicRegularGrid; //Field offset: 0x58
	public PhysicsShapesData RuntimeDynamicShapes; //Field offset: 0x60
	public PhysicsLinkedListData<RigidBodyData> RuntimeDynamicBodies; //Field offset: 0x68
	public PhysicsLinkedListData<ConstraintPointersData> ConstraintPointers; //Field offset: 0x70
	public PhysicsConstraintsData Constraints; //Field offset: 0x78
	public PhysicsLinkedListData<PhysicsBodyId> ChangedBodiesGroup; //Field offset: 0x80
	public PhysicsLinkedListData<PhysicsBodyId> IslandSourcesBodiesGroup; //Field offset: 0x88
	public PhysicsLinkedListData<PhysicsBodyId> AwakeBodiesGroup; //Field offset: 0x90
	public PhysicsLinkedListData<PhysicsBodyId> TerrainBodiesGroup; //Field offset: 0x98
	public readonly Dictionary<PhysicsBodyId, HashSet`1<Int32>> BodiesContacts; //Field offset: 0xA0
	public readonly Dictionary<PhysicsBodyId, HashSet`1<PhysicsBodyId>> BodiesContactsGraph; //Field offset: 0xA8
	public PhysicsLinkedListData<BroadPhaseContactData> BroadPhaseContacts; //Field offset: 0xB0
	public PhysicsNarrowPhaseData NarrowPhaseData; //Field offset: 0xB8
	public PhysicsListData<ManifoldPoint> NarrowPhaseContactPointsManifolds; //Field offset: 0xC0
	public PhysicsListData<NarrowPhaseContactPointInfo> NarrowPhaseContactPointsInfo; //Field offset: 0xC8
	public PhysicsListData<ManifoldPoint> NarrowPhaseContactPointsManifoldsPrev; //Field offset: 0xD0
	public PhysicsListData<NarrowPhaseContactPointInfo> NarrowPhaseContactPointsInfoPrev; //Field offset: 0xD8
	public PhysicsListData<NarrowPhaseContactCache> NarrowPhaseContactCaches; //Field offset: 0xE0
	public PhysicsListData<NarrowPhaseContactCache> NarrowPhaseContactCachesPrev; //Field offset: 0xE8
	public int IslandBodiesCount; //Field offset: 0xF0
	public PhysicsBodyId[] IslandBodies; //Field offset: 0xF8
	public Int32[] IslandContacts; //Field offset: 0x100
	public PhysicsListData<PhysicsIslandData> Islands; //Field offset: 0x108
	public PhysicsListData<PhysicsBodiesContactEventData> BodiesContactEvents; //Field offset: 0x110

	public PhysicsData() { }

}

