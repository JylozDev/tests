namespace Game.Battle.Entities.Plot.CashLoot;

public static class CashZoneSpatialStruct
{
	private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData; //Field offset: 0x0

	public static int AddCashZone(CashZone cashZone) { }

	public static int AddPlayer(Collider collider, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Init() { }

	public static void RemoveCashZone(int spatialStructId) { }

	public static void RemovePlayer(int spatialStructId) { }

	public static void UpdatePlayer(int spatialStructId) { }

}

