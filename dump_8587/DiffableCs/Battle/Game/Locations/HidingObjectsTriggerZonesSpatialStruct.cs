namespace Game.Locations;

public static class HidingObjectsTriggerZonesSpatialStruct
{
	private static TriggerZonesSpatialStructData _triggerZonesSpatialStructData; //Field offset: 0x0

	public static int AddHidingInteractionView(HidingInteractionView hidingInteractionView, Action<Int32, Collider> onTriggerEnterCallback, Action<Int32, Collider> onTriggerExitCallback) { }

	public static int AddHidingObjectView(HidingObjectView hidingObjectView) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Init() { }

	public static void RemoveHidingInteractionView(int hidingInteractionSpatialStructId) { }

	public static void RemoveHidingObjectView(int hidingObjectSpatialStructId) { }

	public static void UpdateHidingInteractionView(int spatialStructId) { }

	public static void UpdateHidingObjectView(int spatialStructId) { }

}

