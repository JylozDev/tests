namespace Utils.TriggerZones;

public static class TriggerZonesSpatialStruct
{
	private static readonly IBVHTree _tree; //Field offset: 0x0
	private const int _nullId = -1; //Field offset: 0x0
	private static readonly IPhysicsRegularGrid _regularGrid; //Field offset: 0x8

	private static TriggerZonesSpatialStruct() { }

	public static int AddEntity(TriggerZonesSpatialStructData data, Collider collider, bool isDynamic, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	public static int AddTriggerZone(TriggerZonesSpatialStructData data, Collider collider, bool isDynamic, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	public static TriggerZonesSpatialStructData BuildData(float positionChangeTolerance = 0,1, float orientationChangeTolerance = 0,1, float zoneCenterX = 0, float zoneCenterY = 0, float zoneCenterZ = 0, float zoneExtensionX = 250, float zoneExtensionY = 250, float zoneExtensionZ = 250, float regularGridCellSize = 5, int startCapacity = 32) { }

	private static void ExitFromAllEntityContacts(TriggerZonesSpatialStructData data, int entityId) { }

	private static void ExitFromAllTriggerZoneContacts(TriggerZonesSpatialStructData data, int triggerZoneId) { }

	private static void FreeDataForEntity(TriggerZonesSpatialStructData data, int entityId) { }

	private static void FreeDataForEntityDynamicGroup(TriggerZonesSpatialStructData data, int entityDynamicGroupId) { }

	private static void FreeDataForTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId) { }

	private static void FreeDataForTriggerZoneDynamicGroup(TriggerZonesSpatialStructData data, int triggerZoneDynamicGroupId) { }

	private static void FreeHashSet(TriggerZonesSpatialStructData data, HashSet<Int32> hashSet) { }

	private static HashSet<Int32> GetHashSet(TriggerZonesSpatialStructData data) { }

	private static bool IsFinite(Vector3 vector) { }

	private static void LogNonFiniteBoundsOnce(ref TriggerZonesEntityData entity, Vector3 boundsMin, Vector3 boundsMax) { }

	private static void OnEntityTransformChanged(TriggerZonesSpatialStructData data, int entityId) { }

	private static void OnTriggerZoneTransformChanged(TriggerZonesSpatialStructData data, int triggerZoneId) { }

	public static void OverlapSphereTriggerZones(TriggerZonesSpatialStructData data, Vector3 origin, float radius, List<ValueTuple`2<Int32, Vector3>> results) { }

	public static void RaycastTriggerZones(TriggerZonesSpatialStructData data, Ray ray, float rayLength, List<ValueTuple`2<Int32, RaycastHit>> results) { }

	public static void RemoveEntity(TriggerZonesSpatialStructData data, int entityId) { }

	public static void RemoveTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId) { }

	private static int ReserveDataForEntity(TriggerZonesSpatialStructData data) { }

	private static int ReserveDataForEntityDynamicGroup(TriggerZonesSpatialStructData data) { }

	private static int ReserveDataForTriggerZone(TriggerZonesSpatialStructData data) { }

	private static int ReserveDataForTriggerZoneDynamicGroup(TriggerZonesSpatialStructData data) { }

	public static void UpdateAllEntities(TriggerZonesSpatialStructData data) { }

	public static void UpdateAllTriggerZones(TriggerZonesSpatialStructData data) { }

	public static void UpdateEntity(TriggerZonesSpatialStructData data, int entityId) { }

	public static void UpdateTriggerZone(TriggerZonesSpatialStructData data, int triggerZoneId) { }

}

