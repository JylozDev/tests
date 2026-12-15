namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeTransformationViewUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDataInterpolationModel _grenadeDataInterpolationModel; //Field offset: 0x20
	private GrenadeRotationModel _grenadeRotation; //Field offset: 0x28
	private IMovementModel _movement; //Field offset: 0x30
	private GrenadeView _view; //Field offset: 0x38

	public GrenadeTransformationViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeTransformationViewUpdater Init(GrenadeClientModel client, GrenadeView view) { }

	protected virtual void OnUpdate() { }

}

