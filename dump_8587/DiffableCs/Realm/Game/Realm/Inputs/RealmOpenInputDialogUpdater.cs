namespace Game.Realm.Inputs;

public class RealmOpenInputDialogUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly RealmLeaveGameDialogRules _realmLeaveGameDialogRules; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x28

	public RealmOpenInputDialogUpdater(GlobalModel globalModel, RealmModel realmModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent) { }

	private bool IsAnyClanShowdownActive() { }

	private void OpenSideMenuOrClearSelection() { }

	public override void Update() { }

}

