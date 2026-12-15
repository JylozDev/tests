namespace Game.Battle.Markers.ObserverPingMarker;

public class CameraPingMarkerUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x28
	private CameraEntityView _cameraEntityView; //Field offset: 0x30
	private PingMarkTypeDescription _result; //Field offset: 0x38

	public CameraPingMarkerUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private void DisposePingMarker() { }

	public CameraPingMarkerUpdater Init(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, CameraEntityView cameraEntityView) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

