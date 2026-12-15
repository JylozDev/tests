//Type is in global namespace

public class AkRoomManager
{
	private static AkRoomManager m_Instance; //Field offset: 0x0
	private readonly List<AkRoomPortal> m_Portals; //Field offset: 0x10
	private readonly List<AkRoomPortal> m_PortalsToUpdate; //Field offset: 0x18
	private readonly List<AkSurfaceReflector> m_Reflectors; //Field offset: 0x20
	private readonly List<AkSurfaceReflector> m_ReflectorsToUpdate; //Field offset: 0x28

	public AkRoomManager() { }

	public static void Init() { }

	public static void RegisterPortal(AkRoomPortal portal) { }

	public static void RegisterPortalUpdate(AkRoomPortal portal) { }

	public static void RegisterReflector(AkSurfaceReflector reflector) { }

	public static void RegisterRoomUpdate(AkRoom room) { }

	public static void Terminate() { }

	public static void UnregisterPortal(AkRoomPortal portal) { }

	public static void UnregisterReflector(AkSurfaceReflector reflector) { }

	public static void Update() { }

}

