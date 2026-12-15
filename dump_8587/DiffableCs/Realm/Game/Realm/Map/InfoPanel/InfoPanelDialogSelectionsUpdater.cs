namespace Game.Realm.Map.InfoPanel;

public class InfoPanelDialogSelectionsUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20
	private RealmSelection _lastSelection; //Field offset: 0x28

	public InfoPanelDialogSelectionsUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, RealmInfoPanelDialogView view, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent) { }

	public override void Update() { }

}

