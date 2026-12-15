namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeViewUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeView _grenadeView; //Field offset: 0x20
	private GrenadeDrawTsModel _grenadeDrawTsModel; //Field offset: 0x28
	private GrenadeDataInterpolationModel _dataInterpolationModel; //Field offset: 0x30
	private bool _isTriggered; //Field offset: 0x38
	private bool _isVisible; //Field offset: 0x39

	public GrenadeViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeViewUpdater Init(GrenadeView grenadeView, GrenadeClientModel grenadeClientModel) { }

	protected virtual void OnUpdate() { }

}

