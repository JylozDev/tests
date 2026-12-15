namespace Game.Battle;

public class RenderersCullingRoomsViewModel
{
	private readonly Dictionary<Transform, Dictionary`2<Int32, RenderersCullingRoomModel>> _roomsByRoot; //Field offset: 0x10
	private readonly List<RenderersCullingRoomModel> _addedRooms; //Field offset: 0x18
	private readonly List<RenderersCullingRoomModel> _removedRooms; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<Transform, Dictionary`2<Int32, RenderersCullingRoomModel>> <RoomsByRoot>k__BackingField; //Field offset: 0x28

	public IReadOnlyList<RenderersCullingRoomModel> AddedRooms
	{
		 get { } //Length: 5
	}

	public IReadOnlyList<RenderersCullingRoomModel> RemovedRooms
	{
		 get { } //Length: 5
	}

	public Dictionary<Transform, Dictionary`2<Int32, RenderersCullingRoomModel>> RoomsByRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RenderersCullingRoomsViewModel() { }

	public void AddRooms(Transform root, List<RenderersCullingRoom> rooms) { }

	public void ClearChanges() { }

	public IReadOnlyList<RenderersCullingRoomModel> get_AddedRooms() { }

	public IReadOnlyList<RenderersCullingRoomModel> get_RemovedRooms() { }

	[CompilerGenerated]
	public Dictionary<Transform, Dictionary`2<Int32, RenderersCullingRoomModel>> get_RoomsByRoot() { }

	public void RemoveRooms(Transform root) { }

}

