namespace Utils.RenderersCullingSystem;

public class RoomsRenderersCuller
{
	private class RoomState
	{
		public readonly RenderersCullingRoomModel Model; //Field offset: 0x10
		public readonly Int32[] VisibilityIndices; //Field offset: 0x18

		public RoomState(RenderersCullingRoomModel model, Int32[] visibilityIndices) { }

	}

	private readonly RenderersVisibility _visibility; //Field offset: 0x10
	private readonly List<RoomState> _rooms; //Field offset: 0x18

	public RoomsRenderersCuller(RenderersVisibility visibility) { }

	public void Add(RenderersCullingRoomModel roomModel) { }

	private static bool IsClosed(RenderersCullingRoom room) { }

	private static bool IsInsideCameraVolume(RenderersCullingRoom room, Vector3 position) { }

	public void Remove(RenderersCullingRoomModel roomModel) { }

	private void SetCulled(RoomState state, bool isCulled) { }

	public void Update(Vector3 cameraPosition) { }

}

