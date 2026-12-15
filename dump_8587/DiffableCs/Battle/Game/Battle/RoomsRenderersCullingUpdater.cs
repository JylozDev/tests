namespace Game.Battle;

public class RoomsRenderersCullingUpdater : IUpdater
{
	private readonly RenderersCullingRoomsViewModel _roomsViewModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly RoomsRenderersCuller _roomsRenderersCuller; //Field offset: 0x20

	public RoomsRenderersCullingUpdater(RenderersCullingRoomsViewModel roomsViewModel, List<RenderersCullingRoomModel> rooms, RenderersVisibility visibility, BattleCameraModel cameraModel) { }

	public override void Update() { }

}

