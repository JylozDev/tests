namespace Game.Locations.RustlingBushes;

public static class RustlingBushesTriggerZonesSpatialStruct
{
	private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData; //Field offset: 0x0

	public static int AddBushesSoundEntity(BushesSoundView bushesSoundView, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	public static int AddRustlingBush(RustlingBush rustlingBush) { }

	public static int AddRustlingSoundEntity(RustlingSoundView rustlingSoundView, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Init() { }

	public static void RemoveBushesSoundEntity(int bushesSoundEntitySpatialStructId) { }

	public static void RemoveRustlingBush(int rustlingBushSpatialStructId) { }

	public static void RemoveRustlingSoundEntity(int rustlingSoundEntitySpatialStructId) { }

	public static void UpdateEntity(int spatialStructId) { }

}

