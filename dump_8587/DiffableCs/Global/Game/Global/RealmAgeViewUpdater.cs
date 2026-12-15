namespace Game.Global;

public class RealmAgeViewUpdater : UpdaterPoolItem, IUpdater
{
	private RealmEntryView _view; //Field offset: 0x20
	private RealmEntry _realm; //Field offset: 0x28
	private INow _now; //Field offset: 0x30
	private SwitchRealmViewDescription _switchRealmViewDescription; //Field offset: 0x38
	private GlobalModel _globalModel; //Field offset: 0x40
	private UpdaterPool _updaterPool; //Field offset: 0x48
	private IRegisterDisposable _disposable; //Field offset: 0x50
	private long _lifetimeEndTs; //Field offset: 0x58
	private long _oldStartTs; //Field offset: 0x60
	private IUpdater _pointerButtonDelayInputUpdater; //Field offset: 0x68
	private IUpdater _openTooltipMiniOnTriggerUpdater; //Field offset: 0x70
	private bool _isOld; //Field offset: 0x78
	private bool _isLifetimeEnded; //Field offset: 0x79

	public RealmAgeViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	private void CreateOldRealmTooltipUpdaters() { }

	protected virtual void Dispose() { }

	public RealmAgeViewUpdater Init(RealmEntryView view, RealmEntry realm, INow now, SwitchRealmViewDescription switchRealmViewDescription, GlobalModel globalModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	protected virtual void OnUpdate() { }

}

