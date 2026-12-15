namespace Game.MainMenu;

public class RealmInfoSelectedViewUpdater : UpdaterPoolItem, IUpdater
{
	private RealmEntryView _view; //Field offset: 0x20
	private RealmsInfoModel _realmsInfo; //Field offset: 0x28
	private RealmEntry _realm; //Field offset: 0x30

	public RealmInfoSelectedViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public RealmInfoSelectedViewUpdater Init(RealmEntryView view, RealmsInfoModel realmsInfo, RealmEntry realm) { }

	protected virtual void OnUpdate() { }

}

