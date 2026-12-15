namespace Game.Battle.Entities.Building.Updaters;

public class RoomCullingViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private IRoomCulledView _view; //Field offset: 0x20
	private RenderersCullingRoomModel _roomModel; //Field offset: 0x28
	private bool _isCulled; //Field offset: 0x30

	public RoomCullingViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public RoomCullingViewUpdater Init(IRoomCulledView view, RenderersCullingRoomModel roomModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

