namespace Game.Global.UI;

public class MenuRealmInfoUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly MenuRealmInfoView _view; //Field offset: 0x18
	private readonly CopyRealmIdUpdater _realmIdUpdater; //Field offset: 0x20

	public MenuRealmInfoUpdater(GlobalModel globalModel, MenuRealmInfoView view, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	public override void Update() { }

}

