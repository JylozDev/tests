namespace Game.Battle.Locations.BreakableEffects;

public static class BreakableEffectTriggerZonesSpatialStruct
{
	private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData; //Field offset: 0x0

	public static int AddBreakableEffect(Collider collider, Action<Int32, Collider> onTriggerEnter) { }

	public static int AddEntity(Collider collider) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Init() { }

	public static void OverlapSphereBreakableEffects(Vector3 origin, float radius, List<ValueTuple`2<Int32, Vector3>> results) { }

	public static void RaycastBreakableEffects(Ray ray, float rayLength, List<ValueTuple`2<Int32, RaycastHit>> results) { }

	public static void RemoveBreakableEffect(int spatialStructId) { }

	public static void RemoveEntity(int entitySpatialStructId) { }

	public static void UpdateEntity(int spatialStructId) { }

}

