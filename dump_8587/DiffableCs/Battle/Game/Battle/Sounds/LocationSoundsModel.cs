namespace Game.Battle.Sounds;

public class LocationSoundsModel
{
	public readonly List<AkEvent> IncomingEvents; //Field offset: 0x10
	public readonly List<AkEvent> RemovingEvents; //Field offset: 0x18
	public readonly List<AkRoom> IncomingRooms; //Field offset: 0x20
	public readonly List<AkRoom> RemovingRooms; //Field offset: 0x28
	public readonly List<AkSurfaceReflector> IncomingSurfaceReflectors; //Field offset: 0x30
	public readonly List<AkSurfaceReflector> RemovingSurfaceReflectors; //Field offset: 0x38
	public readonly List<AkRoomPortal> IncomingPortals; //Field offset: 0x40
	public readonly List<AkRoomPortal> RemovingPortals; //Field offset: 0x48

	public LocationSoundsModel() { }

	public void AddEvent(AkEvent soundEvent) { }

	public void AddPortal(AkRoomPortal portal) { }

	public void AddRoom(AkRoom room) { }

	public void AddSurfaceReflector(AkSurfaceReflector surfaceReflector) { }

	public void RemoveEvent(AkEvent soundEvent) { }

	public void RemovePortal(AkRoomPortal portal) { }

	public void RemoveRoom(AkRoom room) { }

	public void RemoveSurfaceReflector(AkSurfaceReflector surfaceReflector) { }

}

