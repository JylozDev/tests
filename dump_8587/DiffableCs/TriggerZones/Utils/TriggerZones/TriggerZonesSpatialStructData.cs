namespace Utils.TriggerZones;

public class TriggerZonesSpatialStructData
{
	public float PositionChangeSqrTolerance; //Field offset: 0x10
	public float OrientationChangeSqrTolerance; //Field offset: 0x14
	public BVHTreeData TriggerZonesTree; //Field offset: 0x18
	public PhysicsRegularGridData EntitiesRegularGrid; //Field offset: 0x20
	public PhysicsLinkedListData<TriggerZonesTriggerZoneData> TriggerZones; //Field offset: 0x28
	public PhysicsLinkedListLinksData TriggerZonesDynamicGroupLinks; //Field offset: 0x30
	public Int32[] TriggerZonesDynamicGroupTriggerZonesIds; //Field offset: 0x38
	public Boolean[] TriggerZonesDynamicGroupLastEnabled; //Field offset: 0x40
	public PhysicsLinkedListData<TriggerZonesEntityData> Entities; //Field offset: 0x48
	public PhysicsLinkedListLinksData EntitiesDynamicGroupLinks; //Field offset: 0x50
	public Int32[] EntitiesDynamicGroupEntitiesIds; //Field offset: 0x58
	public Boolean[] EntitiesDynamicGroupLastEnabled; //Field offset: 0x60
	public readonly Dictionary<Int32, HashSet`1<Int32>> ContactsEntityToTriggerZone; //Field offset: 0x68
	public readonly Dictionary<Int32, HashSet`1<Int32>> ContactsTriggerZoneToEntity; //Field offset: 0x70
	public readonly List<HashSet`1<Int32>> HashSetPool; //Field offset: 0x78
	public int HashSetPoolItemsCount; //Field offset: 0x80
	public readonly List<Int32> SpatialStructQueriesResult; //Field offset: 0x88
	public readonly List<Int32> Entered; //Field offset: 0x90
	public readonly List<Int32> Exited; //Field offset: 0x98

	public TriggerZonesSpatialStructData() { }

}

