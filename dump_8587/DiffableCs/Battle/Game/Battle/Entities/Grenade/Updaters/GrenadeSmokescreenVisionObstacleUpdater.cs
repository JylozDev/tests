namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeSmokescreenVisionObstacleUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDataInterpolationModel _dataInterpolation; //Field offset: 0x20
	private GrenadeDescription _grenadeDescription; //Field offset: 0x28
	private GrenadeView _view; //Field offset: 0x30
	private INow _now; //Field offset: 0x38
	private bool _isTriggered; //Field offset: 0x40
	private long _smokescreenEndTs; //Field offset: 0x48
	private bool _isBlocked; //Field offset: 0x50

	public GrenadeSmokescreenVisionObstacleUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeSmokescreenVisionObstacleUpdater Init(GrenadeDataInterpolationModel dataInterpolation, GrenadeDescription grenadeDescription, GrenadeView view, INow now) { }

	protected virtual void OnUpdate() { }

}

