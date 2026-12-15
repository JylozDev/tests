//Type is in global namespace

public static class AkRoomAwareManager
{
	private static readonly HashSet<AkRoomAwareObject> m_RoomAwareObjects; //Field offset: 0x0
	private static readonly HashSet<AkRoomAwareObject> m_RoomAwareObjectToUpdate; //Field offset: 0x8

	private static AkRoomAwareManager() { }

	public static void ObjectEnteredRoom(Collider collider, AkRoom room) { }

	public static void ObjectEnteredRoom(AkRoomAwareObject roomAwareObject, AkRoom room) { }

	public static void ObjectExitedRoom(Collider collider, AkRoom room) { }

	public static void ObjectExitedRoom(AkRoomAwareObject roomAwareObject, AkRoom room) { }

	public static void RegisterRoomAwareObject(AkRoomAwareObject roomAwareObject) { }

	public static void RegisterRoomAwareObjectForUpdate(AkRoomAwareObject roomAwareObject) { }

	public static void UnregisterRoomAwareObject(AkRoomAwareObject roomAwareObject) { }

	public static void UpdateRoomAwareObjects() { }

}

